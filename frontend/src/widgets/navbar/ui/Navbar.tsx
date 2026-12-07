import { NavLink } from 'react-router-dom';
import { useAuth } from '@/features/auth';
import '@/widgets/navbar/ui/Navbar.css';

export function Navbar() {
  const { student, logout } = useAuth();

  return (
    <header className="st-navbar">
      <div className="st-navbar-inner">
        <div className="st-navbar-left">
          <span className="st-brand">StudyTrack</span>
          <nav className="st-nav-links" aria-label="Navegación principal">
            <NavLink
              to="/"
              end
              className={({ isActive }) =>
                isActive ? 'st-nav-link active' : 'st-nav-link'
              }
            >
              Tareas
            </NavLink>
            <NavLink
              to="/subjects"
              className={({ isActive }) =>
                isActive ? 'st-nav-link active' : 'st-nav-link'
              }
            >
              Materias
            </NavLink>
          </nav>
        </div>

        <div className="st-navbar-right">
          {student && <span className="st-user-name">{student.fullName}</span>}
          <button
            type="button"
            className="st-btn st-btn-secondary"
            onClick={logout}
          >
            Cerrar sesión
          </button>
        </div>
      </div>
    </header>
  );
}
