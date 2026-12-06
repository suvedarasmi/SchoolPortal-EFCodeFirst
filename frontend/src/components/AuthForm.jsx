import { useState } from 'react';

const initialForm = { name: '', dateOfBirth: '', designation: 'Student', email: '', password: '' };

/** Sign-in form, or the registration form: Name, Date of birth, Designation (Student/Teacher), Email and Password. */
export default function AuthForm({ mode, onSubmit, error }) {
  const [form, setForm] = useState(initialForm);
  const isRegister = mode === 'register';

  function handleChange(event) {
    setForm({ ...form, [event.target.name]: event.target.value });
  }

  function handleSubmit(event) {
    event.preventDefault();
    onSubmit(form);
  }

  return (
    <form className="panel auth" onSubmit={handleSubmit}>
      {isRegister && (
        <>
          <label>
            Full name
            <input name="name" value={form.name} onChange={handleChange} required minLength="2" />
          </label>
          <label>
            Date of birth
            <input type="date" name="dateOfBirth" value={form.dateOfBirth} onChange={handleChange} required />
          </label>
          <label>
            Designation
            <select name="designation" value={form.designation} onChange={handleChange}>
              <option>Student</option>
              <option>Teacher</option>
            </select>
          </label>
        </>
      )}

      <label>
        Email
        <input type="email" name="email" value={form.email} onChange={handleChange} required />
      </label>
      <label>
        Password
        <input type="password" name="password" value={form.password} onChange={handleChange} required minLength="8" />
      </label>

      {error && <p role="alert" className="error">{error}</p>}

      <button>{isRegister ? 'Create account' : 'Sign in'}</button>
    </form>
  );
}
