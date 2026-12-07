import { useAuth } from '@/features/auth';
import { Navbar } from '@/widgets/navbar';
import { TasksManager } from '@/widgets/tasks-manager';

export function DashboardPage() {
  const { student } = useAuth();

  return (
    <>
      <Navbar />
      <main className="st-container">
        <header className="st-page-header">
          <h1 className="st-title">Panel de tareas</h1>
          <p className="st-subtitle" style={{ marginBottom: 0 }}>
            Bienvenido, {student?.fullName}. Revisa tus fechas de entrega y progreso académico.
          </p>
        </header>
        <TasksManager />
      </main>
    </>
  );
}
