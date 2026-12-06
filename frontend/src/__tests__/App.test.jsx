import { act, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import App from '../App';
import api from '../api/client';

jest.mock('../api/client', () => ({
  __esModule: true,
  TOKEN_KEY: 'schoolPortalToken',
  USER_KEY: 'schoolPortalUser',
  default: { get: jest.fn(), post: jest.fn(), put: jest.fn(), delete: jest.fn() }
}));

function signInAs(role) {
  localStorage.setItem('schoolPortalToken', 'jwt');
  localStorage.setItem('schoolPortalUser', JSON.stringify({ name: 'Test User', email: 'u@test.com', role }));
}

beforeEach(() => {
  jest.clearAllMocks();
  localStorage.clear();
  window.history.pushState({}, '', '/');
  api.get.mockResolvedValue({ data: [{ id: 1, studentName: 'Asha', email: 'asha@test.com', course: 'Science', grade: 90 }] });
});

test('a visitor who is not signed in sees the sign-in page', () => {
  render(<App />);

  expect(screen.getByRole('heading', { name: /welcome back/i })).toBeInTheDocument();
  expect(api.get).not.toHaveBeenCalled();
});

test('a signed-in Teacher gets the full CRUD dashboard', async () => {
  signInAs('Teacher');

  render(<App />);

  expect(await screen.findByText('Asha')).toBeInTheDocument();
  expect(screen.getByText(/teacher access/i)).toBeInTheDocument();
  expect(screen.getByRole('button', { name: /add record/i })).toBeInTheDocument();
});

test('a signed-in Student gets a read-only dashboard', async () => {
  signInAs('Student');

  render(<App />);

  expect(await screen.findByText('Asha')).toBeInTheDocument();
  expect(screen.getByText(/student access/i)).toBeInTheDocument();
  expect(screen.queryByRole('button', { name: /add record/i })).not.toBeInTheDocument();
});

test('Sign out clears the stored session and returns to the sign-in page', async () => {
  const user = userEvent.setup();
  signInAs('Teacher');
  render(<App />);
  await screen.findByText('Asha');

  await user.click(screen.getByRole('button', { name: /sign out/i }));

  expect(screen.getByRole('heading', { name: /welcome back/i })).toBeInTheDocument();
  expect(localStorage.getItem('schoolPortalToken')).toBeNull();
});

test('an expired token (401 event) sends the user back to the sign-in page', async () => {
  signInAs('Student');
  render(<App />);
  await screen.findByText('Asha');

  act(() => {
    window.dispatchEvent(new Event('auth:unauthorized'));
  });

  expect(screen.getByRole('heading', { name: /welcome back/i })).toBeInTheDocument();
});
