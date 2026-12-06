import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import Register from '../pages/Register';
import api from '../api/client';

jest.mock('../api/client', () => ({
  __esModule: true,
  default: { get: jest.fn(), post: jest.fn(), put: jest.fn(), delete: jest.fn() }
}));

beforeEach(() => jest.clearAllMocks());

async function fillForm(user, designation) {
  await user.type(screen.getByLabelText(/full name/i), 'Test Person');
  fireEvent.change(screen.getByLabelText(/date of birth/i), { target: { value: '1990-05-01' } });
  await user.selectOptions(screen.getByLabelText(/designation/i), designation);
  await user.type(screen.getByLabelText(/email/i), 'person@school.com');
  await user.type(screen.getByLabelText(/password/i), 'Password123!');
  await user.click(screen.getByRole('button', { name: /create account/i }));
}

test('registers a Teacher with Name, Date of Birth, Designation, Email and Password', async () => {
  const user = userEvent.setup();
  const onAuth = jest.fn();
  const session = { token: 'jwt', name: 'Test Person', email: 'person@school.com', role: 'Teacher' };
  api.post.mockResolvedValueOnce({ data: session });
  render(<MemoryRouter><Register onAuth={onAuth} /></MemoryRouter>);

  await fillForm(user, 'Teacher');

  await waitFor(() =>
    expect(api.post).toHaveBeenCalledWith('/Auth/register', {
      name: 'Test Person',
      dateOfBirth: '1990-05-01',
      designation: 'Teacher',
      email: 'person@school.com',
      password: 'Password123!'
    })
  );
  expect(onAuth).toHaveBeenCalledWith(session);
});

test('registers a Student', async () => {
  const user = userEvent.setup();
  api.post.mockResolvedValueOnce({ data: { token: 'jwt', role: 'Student' } });
  render(<MemoryRouter><Register onAuth={jest.fn()} /></MemoryRouter>);

  await fillForm(user, 'Student');

  await waitFor(() => expect(api.post).toHaveBeenCalledWith('/Auth/register', expect.objectContaining({ designation: 'Student' })));
});

test('a duplicate email shows the API message and does not sign in', async () => {
  const user = userEvent.setup();
  const onAuth = jest.fn();
  api.post.mockRejectedValueOnce({ response: { status: 409, data: { message: 'Email is already registered.' } } });
  render(<MemoryRouter><Register onAuth={onAuth} /></MemoryRouter>);

  await fillForm(user, 'Student');

  expect(await screen.findByRole('alert')).toHaveTextContent('Email is already registered.');
  expect(onAuth).not.toHaveBeenCalled();
});
