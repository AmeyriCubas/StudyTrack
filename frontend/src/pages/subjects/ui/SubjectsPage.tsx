import { Navbar } from '@/widgets/navbar';
import { SubjectsManager } from '@/widgets/subjects-manager';

export function SubjectsPage() {
  return (
    <>
      <Navbar />
      <main className="st-container">
        <header className="st-page-header">
          <h1 className="st-title">Materias académicas</h1>
          <p className="st-subtitle" style={{ marginBottom: 0 }}>
            Organiza las asignaturas que estás cursando este período.
          </p>
        </header>
        <SubjectsManager />
      </main>
    </>
  );
}
