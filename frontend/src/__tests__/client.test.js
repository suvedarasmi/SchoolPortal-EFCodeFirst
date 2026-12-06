import { attachToken, handleResponseError } from '../api/client';

beforeEach(() => localStorage.clear());

describe('request interceptor (JWT sent in the Authorization header)', () => {
  test('adds the Bearer token when a user is signed in', () => {
    localStorage.setItem('schoolPortalToken', 'abc.def.ghi');

    const config = attachToken({ headers: {} });

    expect(config.headers.Authorization).toBe('Bearer abc.def.ghi');
  });

  test('adds no header when nobody is signed in', () => {
    const config = attachToken({ headers: {} });

    expect(config.headers.Authorization).toBeUndefined();
  });
});

describe('response interceptor (expired session)', () => {
  test('clears the session and announces it on a 401 from the API', async () => {
    localStorage.setItem('schoolPortalToken', 'expired');
    localStorage.setItem('schoolPortalUser', '{"name":"Sam"}');
    const listener = jest.fn();
    window.addEventListener('auth:unauthorized', listener);

    await expect(handleResponseError({ response: { status: 401 }, config: { url: '/Records' } })).rejects.toBeDefined();

    expect(localStorage.getItem('schoolPortalToken')).toBeNull();
    expect(localStorage.getItem('schoolPortalUser')).toBeNull();
    expect(listener).toHaveBeenCalledTimes(1);
    window.removeEventListener('auth:unauthorized', listener);
  });

  test('a failed login (401 from /Auth/login) is not treated as an expired session', async () => {
    const listener = jest.fn();
    window.addEventListener('auth:unauthorized', listener);

    await expect(handleResponseError({ response: { status: 401 }, config: { url: '/Auth/login' } })).rejects.toBeDefined();

    expect(listener).not.toHaveBeenCalled();
    window.removeEventListener('auth:unauthorized', listener);
  });

  test('other errors are passed through untouched', async () => {
    const error = { response: { status: 500 }, config: { url: '/Records' } };

    await expect(handleResponseError(error)).rejects.toBe(error);
  });
});
