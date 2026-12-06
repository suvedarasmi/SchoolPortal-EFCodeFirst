import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import Login from '../pages/Login';
import api from '../api/client';

jest.mock('../api/client', () => ({
  __esModule: true,
  default: { get: jest.fn(), post: jest.fn(), put: jest.fn(), delete: jest.fn() }
}));

beforeEach(() => jest.clearAllMocks());

async function fillAndSubmit(user) {
  await user.type(screen.getByLabelText(/email/i), 'priya@school.com');
  await user.type(screen.getByLabelText(/password/i), 'Password123!');
  await user.click(screen.getByRole('button', { name: /sign in/i }));
}

test('successful login posts only the email and password, then reports the session', async () => {
  const user = userEvent.setup();
  const onAuth = jest.fn();
  const session = { token: 'jwt', name: 'Priya', email: 'priya@school.com', role: 'Teacher' };
  api.post.mockResolvedValueOnce({ data: session });
  render(<MemoryRouter><Login onAuth={onAuth} /></MemoryRouter>);

  await fillAndSubmit(user);

  await waitFor(() => expect(api.post).toHaveBeenCalledWith('/Auth/login', { email: 'priya@school.com', password: 'Password123!' }));
  expect(onAuth).toHaveBeenCalledWith(session);
});

test('wrong credentials show the API message and do not sign in', async () => {
  const user = userEvent.setup();
  const onAuth = jest.fn();
  api.post.mockRejectedValueOnce({ response: { status: 401, data: { message: 'Invalid email or password.' } } });
  render(<MemoryRouter><Login onAuth={onAuth} /></MemoryRouter>);

  await fillAndSubmit(user);

  expect(await screen.findByRole('alert')).toHaveTextContent('Invalid email or password.');
  expect(onAuth).not.toHaveBeenCalled();
});

test('a network failure shows a connection hint', async () => {
  const user = userEvent.setup();
  api.post.mockRejectedValueOnce(new Error('Network Error'));
  render(<MemoryRouter><Login onAuth={jest.fn()} /></MemoryRouter>);

  await fillAndSubmit(user);

  expect(await screen.findByRole('alert')).toHaveTextContent(/unable to sign in/i);
});
