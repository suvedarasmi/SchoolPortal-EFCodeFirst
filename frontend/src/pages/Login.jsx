import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import api from '../api/client';
import AuthForm from '../components/AuthForm';

export default function Login({ onAuth }) {
  const [error, setError] = useState('');
  const navigate = useNavigate();

  async function submit(form) {
    try {
      const { data } = await api.post('/Auth/login', { email: form.email, password: form.password });
      onAuth(data);
      navigate('/');
    } catch (e) {
      setError(e.response?.data?.message || 'Unable to sign in. Check the API connection.');
    }
  }

  return (
    <>
      <h1>Welcome back</h1>
      <AuthForm mode="login" onSubmit={submit} error={error} />
      <p>New here? <Link to="/register">Create an account</Link></p>
    </>
  );
}
