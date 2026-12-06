import { useEffect, useState } from 'react';
import { BrowserRouter, Link, Navigate, Route, Routes } from 'react-router-dom';
import { TOKEN_KEY, USER_KEY } from './api/client';
import Dashboard from './pages/Dashboard';
import Login from './pages/Login';
import Register from './pages/Register';
import './styles.css';

function readStoredUser() {
  const raw = localStorage.getItem(USER_KEY);
  return raw ? JSON.parse(raw) : null;
}

function Shell() {
  const [user, setUser] = useState(readStoredUser);

  // The Axios response interceptor announces an expired token with this event.
  useEffect(() => {
    const onUnauthorized = () => setUser(null);
    window.addEventListener('auth:unauthorized', onUnauthorized);
    return () => window.removeEventListener('auth:unauthorized', onUnauthorized);
  }, []);

  function handleAuth(data) {
    localStorage.setItem(TOKEN_KEY, data.token);
    const signedInUser = { name: data.name, email: data.email, role: data.role };
    localStorage.setItem(USER_KEY, JSON.stringify(signedInUser));
    setUser(signedInUser);
  }

  function handleLogout() {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    setUser(null);
  }

  return (
    <main className="app">
      <Link to="/" className="brand">◈ School<span>Portal</span></Link>
      <Routes>
        <Route path="/login" element={user ? <Navigate to="/" /> : <Login onAuth={handleAuth} />} />
        <Route path="/register" element={user ? <Navigate to="/" /> : <Register onAuth={handleAuth} />} />
        <Route path="/" element={user ? <Dashboard user={user} onLogout={handleLogout} /> : <Navigate to="/login" />} />
        <Route path="*" element={<Navigate to="/" />} />
      </Routes>
      <footer>School Portal · Built with ASP.NET Core, EF Core and React</footer>
    </main>
  );
}

export default function App() {
  return (
    <BrowserRouter>
      <Shell />
    </BrowserRouter>
  );
}
