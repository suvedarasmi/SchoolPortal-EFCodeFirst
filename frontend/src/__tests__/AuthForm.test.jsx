import { fireEvent, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import AuthForm from '../components/AuthForm';

test('login form submits email and password', async () => {
  const user = userEvent.setup();
  const submit = jest.fn();
  render(<AuthForm mode="login" onSubmit={submit} />);

  await user.type(screen.getByLabelText(/email/i), 'student@test.com');
  await user.type(screen.getByLabelText(/password/i), 'Password123');
  await user.click(screen.getByRole('button', { name: /sign in/i }));

  expect(submit).toHaveBeenCalledWith(expect.objectContaining({ email: 'student@test.com', password: 'Password123' }));
});

test('login form does not show the registration fields', () => {
  render(<AuthForm mode="login" onSubmit={() => {}} />);

  expect(screen.queryByLabelText(/full name/i)).not.toBeInTheDocument();
  expect(screen.queryByLabelText(/designation/i)).not.toBeInTheDocument();
});

test('register form asks for name, date of birth, designation, email and password', () => {
  render(<AuthForm mode="register" onSubmit={() => {}} />);

  expect(screen.getByLabelText(/full name/i)).toBeInTheDocument();
  expect(screen.getByLabelText(/date of birth/i)).toBeInTheDocument();
  expect(screen.getByLabelText(/designation/i)).toBeInTheDocument();
  expect(screen.getByLabelText(/email/i)).toBeInTheDocument();
  expect(screen.getByLabelText(/password/i)).toBeInTheDocument();
  expect(screen.queryByLabelText(/^role$/i)).not.toBeInTheDocument();
});

test('designation offers exactly Student and Teacher, defaulting to Student', () => {
  render(<AuthForm mode="register" onSubmit={() => {}} />);

  const designation = screen.getByLabelText(/designation/i);

  expect(designation).toHaveValue('Student');
  expect(Array.from(designation.options).map((option) => option.value)).toEqual(['Student', 'Teacher']);
});

test('register form submits the chosen designation', async () => {
  const user = userEvent.setup();
  const submit = jest.fn();
  render(<AuthForm mode="register" onSubmit={submit} />);

  await user.type(screen.getByLabelText(/full name/i), 'Tara Teacher');
  fireEvent.change(screen.getByLabelText(/date of birth/i), { target: { value: '1990-05-01' } });
  await user.selectOptions(screen.getByLabelText(/designation/i), 'Teacher');
  await user.type(screen.getByLabelText(/email/i), 'tara@test.com');
  await user.type(screen.getByLabelText(/password/i), 'Password123!');
  await user.click(screen.getByRole('button', { name: /create account/i }));

  expect(submit).toHaveBeenCalledWith({
    name: 'Tara Teacher',
    dateOfBirth: '1990-05-01',
    designation: 'Teacher',
    email: 'tara@test.com',
    password: 'Password123!'
  });
});

test('shows an error message passed by the page', () => {
  render(<AuthForm mode="login" onSubmit={() => {}} error="Invalid email or password." />);

  expect(screen.getByRole('alert')).toHaveTextContent('Invalid email or password.');
});
