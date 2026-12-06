import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import api from '../api/client';
import AuthForm from '../components/AuthForm';

export default function Register({ onAuth }) {
  const [error, setError] = useState('');
  const navigate = useNavigate();

  async function submit(form) {
    try {
      const { data } = await api.post('/Auth/register', form);
      onAuth(data);
      navigate('/');
    } catch (e) {
      setError(e.response?.data?.message || 'Unable to register.');
    }
  }

  return (
    <>
      <h1>Create your account</h1>
      <AuthForm mode="register" onSubmit={submit} error={error} />
      <p>Already registered? <Link to="/login">Sign in</Link></p>
    </>
  );
}
