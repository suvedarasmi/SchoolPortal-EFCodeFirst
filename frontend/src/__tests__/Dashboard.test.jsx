import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import Dashboard from '../pages/Dashboard';
import api from '../api/client';

jest.mock('../api/client', () => ({
  __esModule: true,
  default: { get: jest.fn(), post: jest.fn(), put: jest.fn(), delete: jest.fn() }
}));

const teacher = { name: 'Tara', role: 'Teacher' };
const student = { name: 'Sam', role: 'Student' };

beforeEach(() => {
  jest.clearAllMocks();
  api.get.mockResolvedValue({ data: [{ id: 1, studentName: 'Asha', email: 'asha@test.com', course: 'Science', grade: 90 }] });
});

describe('API response handling', () => {
  test('teacher sees CRUD controls and successfully loads API records', async () => {
    render(<Dashboard user={teacher} onLogout={() => {}} />);

    expect(await screen.findByText('Asha')).toBeInTheDocument();
    expect(screen.getByRole('heading', { name: /add student record/i })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /add record/i })).toBeInTheDocument();
  });

  test('API failure displays a useful error message', async () => {
    api.get.mockRejectedValueOnce({ response: { status: 500 } });

    render(<Dashboard user={teacher} onLogout={() => {}} />);

    expect(await screen.findByRole('alert')).toHaveTextContent(/could not load records/i);
  });

  test('shows a friendly message when there are no records', async () => {
    api.get.mockResolvedValue({ data: [] });

    render(<Dashboard user={student} onLogout={() => {}} />);

    expect(await screen.findByText(/no student records found/i)).toBeInTheDocument();
  });
});

describe('Student view is read-only', () => {
  test('student sees read-only notice and no CRUD controls', async () => {
    render(<Dashboard user={student} onLogout={() => {}} />);

    expect(await screen.findByText(/read-only access/i)).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: /add record/i })).not.toBeInTheDocument();
    expect(screen.queryByRole('button', { name: /edit/i })).not.toBeInTheDocument();
    expect(screen.queryByRole('button', { name: /delete/i })).not.toBeInTheDocument();
    expect(screen.queryByRole('columnheader', { name: /actions/i })).not.toBeInTheDocument();
  });

  test('student can still read every record', async () => {
    render(<Dashboard user={student} onLogout={() => {}} />);

    expect(await screen.findByText('Asha')).toBeInTheDocument();
    expect(screen.getByText('asha@test.com')).toBeInTheDocument();
  });
});

describe('Teacher view exposes full CRUD controls', () => {
  test('shows Edit and Delete buttons and the Actions column', async () => {
    render(<Dashboard user={teacher} onLogout={() => {}} />);
    await screen.findByText('Asha');

    expect(screen.getByRole('button', { name: /^edit$/i })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /^delete$/i })).toBeInTheDocument();
    expect(screen.getByRole('columnheader', { name: /actions/i })).toBeInTheDocument();
    expect(screen.queryByText(/read-only access/i)).not.toBeInTheDocument();
  });

  test('teacher submits create request and refreshes the list', async () => {
    const user = userEvent.setup();
    api.post.mockResolvedValueOnce({ data: {} });
    api.get.mockResolvedValue({ data: [] });
    render(<Dashboard user={teacher} onLogout={() => {}} />);

    await screen.findByText(/no student records/i);
    await user.type(screen.getByLabelText(/student name/i), 'New Student');
    await user.type(screen.getByLabelText(/^email$/i), 'new@test.com');
    await user.type(screen.getByLabelText(/course/i), 'Physics');
    await user.clear(screen.getByLabelText(/grade/i));
    await user.type(screen.getByLabelText(/grade/i), '85');
    await user.click(screen.getByRole('button', { name: /add record/i }));

    await waitFor(() => expect(api.post).toHaveBeenCalledWith('/Records', expect.objectContaining({ studentName: 'New Student' })));
    await waitFor(() => expect(api.get).toHaveBeenCalledTimes(2));
  });

  test('teacher edits a record: the form is pre-filled and the update is sent', async () => {
    const user = userEvent.setup();
    api.put.mockResolvedValueOnce({});
    render(<Dashboard user={teacher} onLogout={() => {}} />);
    await screen.findByText('Asha');

    await user.click(screen.getByRole('button', { name: /^edit$/i }));

    expect(screen.getByRole('heading', { name: /edit student record/i })).toBeInTheDocument();
    expect(screen.getByLabelText(/student name/i)).toHaveValue('Asha');

    await user.clear(screen.getByLabelText(/course/i));
    await user.type(screen.getByLabelText(/course/i), 'Data Science');
    await user.click(screen.getByRole('button', { name: /update record/i }));

    await waitFor(() => expect(api.put).toHaveBeenCalledWith('/Records/1', expect.objectContaining({ course: 'Data Science' })));
  });

  test('teacher deletes a record after confirming', async () => {
    const user = userEvent.setup();
    jest.spyOn(window, 'confirm').mockReturnValue(true);
    api.delete.mockResolvedValueOnce({});
    render(<Dashboard user={teacher} onLogout={() => {}} />);
    await screen.findByText('Asha');

    await user.click(screen.getByRole('button', { name: /^delete$/i }));

    await waitFor(() => expect(api.delete).toHaveBeenCalledWith('/Records/1'));
  });

  test('teacher does not delete when the confirmation is cancelled', async () => {
    const user = userEvent.setup();
    jest.spyOn(window, 'confirm').mockReturnValue(false);
    render(<Dashboard user={teacher} onLogout={() => {}} />);
    await screen.findByText('Asha');

    await user.click(screen.getByRole('button', { name: /^delete$/i }));

    expect(api.delete).not.toHaveBeenCalled();
  });

  test('shows the API message when saving fails', async () => {
    const user = userEvent.setup();
    api.post.mockRejectedValueOnce({ response: { status: 400, data: { message: 'Course is required.' } } });
    render(<Dashboard user={teacher} onLogout={() => {}} />);
    await screen.findByText('Asha');

    await user.type(screen.getByLabelText(/student name/i), 'New Student');
    await user.type(screen.getByLabelText(/^email$/i), 'new@test.com');
    await user.type(screen.getByLabelText(/course/i), 'Physics');
    await user.click(screen.getByRole('button', { name: /add record/i }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Course is required.');
  });

  test('sign out button calls onLogout', async () => {
    const user = userEvent.setup();
    const logout = jest.fn();
    render(<Dashboard user={teacher} onLogout={logout} />);
    await screen.findByText('Asha');

    await user.click(screen.getByRole('button', { name: /sign out/i }));

    expect(logout).toHaveBeenCalled();
  });
});
