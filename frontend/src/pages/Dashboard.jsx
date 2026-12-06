import { useEffect, useState } from 'react';
import api from '../api/client';

const blankForm = { studentName: '', email: '', course: '', grade: 0 };

const fields = [
  ['studentName', 'Student name', 'text'],
  ['email', 'Email', 'email'],
  ['course', 'Course', 'text'],
  ['grade', 'Grade (0–100)', 'number']
];

/**
 * Lists the student records for everyone. The add / edit / delete controls exist only for Teachers.
 * (The API enforces the same rule, so hiding the controls is a convenience, not the security.)
 */
export default function Dashboard({ user, onLogout }) {
  const [rows, setRows] = useState([]);
  const [form, setForm] = useState(blankForm);
  const [editing, setEditing] = useState(null);
  const [error, setError] = useState('');
  const isTeacher = user.role === 'Teacher';

  async function load() {
    try {
      const { data } = await api.get('/Records');
      setRows(data);
    } catch (e) {
      setError('Could not load records. Ensure the API is running and sign in again if needed.');
    }
  }

  useEffect(() => {
    load();
  }, []);

  function handleChange(event) {
    setForm({ ...form, [event.target.name]: event.target.value });
  }

  async function save(event) {
    event.preventDefault();
    setError('');

    try {
      if (editing) {
        await api.put(`/Records/${editing}`, form);
      } else {
        await api.post('/Records', form);
      }

      setForm(blankForm);
      setEditing(null);
      await load();
    } catch (e) {
      setError(e.response?.data?.message || 'Save failed.');
    }
  }

  async function remove(id) {
    if (!window.confirm('Delete this student record?')) {
      return;
    }

    try {
      await api.delete(`/Records/${id}`);
      await load();
    } catch (e) {
      setError('Delete failed.');
    }
  }

  function startEdit(record) {
    setEditing(record.id);
    setForm({ studentName: record.studentName, email: record.email, course: record.course, grade: record.grade });
  }

  function cancelEdit() {
    setEditing(null);
    setForm(blankForm);
  }

  return (
    <>
      <header className="top">
        <div>
          <span className="eyebrow">SCHOOL PORTAL</span>
          <h1>Good day, {user.name}</h1>
          <p>{user.role} access · Student records</p>
        </div>
        <button className="secondary" onClick={onLogout}>Sign out</button>
      </header>

      {error && <p role="alert" className="error">{error}</p>}

      {isTeacher && (
        <section className="panel">
          <h2>{editing ? 'Edit student record' : 'Add student record'}</h2>
          <form className="record-form" onSubmit={save}>
            {fields.map(([name, label, type]) => (
              <label key={name}>
                {label}
                <input
                  name={name}
                  type={type}
                  value={form[name]}
                  onChange={handleChange}
                  required
                  min={name === 'grade' ? 0 : undefined}
                  max={name === 'grade' ? 100 : undefined}
                />
              </label>
            ))}
            <div className="actions">
              <button>{editing ? 'Update record' : 'Add record'}</button>
              {editing && <button type="button" className="secondary" onClick={cancelEdit}>Cancel</button>}
            </div>
          </form>
        </section>
      )}

      <section className="panel">
        <div className="section-head">
          <div>
            <h2>Student records</h2>
            <p>{rows.length} records</p>
          </div>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Course</th>
                <th>Grade</th>
                {isTeacher && <th>Actions</th>}
              </tr>
            </thead>
            <tbody>
              {rows.map((record) => (
                <tr key={record.id}>
                  <td>{record.studentName}</td>
                  <td>{record.email}</td>
                  <td>{record.course}</td>
                  <td>{record.grade}</td>
                  {isTeacher && (
                    <td>
                      <button className="small secondary" onClick={() => startEdit(record)}>Edit</button>{' '}
                      <button className="small danger" onClick={() => remove(record.id)}>Delete</button>
                    </td>
                  )}
                </tr>
              ))}
              {!rows.length && (
                <tr>
                  <td colSpan={isTeacher ? 5 : 4}>No student records found.</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>

        {!isTeacher && <p className="hint">You have read-only access. Contact a teacher to add or update records.</p>}
      </section>
    </>
  );
}
