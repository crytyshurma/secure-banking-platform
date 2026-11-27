// Placeholder for pages that are built in later phases, so every menu link works today.
export default function ComingSoonPage({ title, phase }) {
  return (
    <>
      <h1 className="page-title" style={{ marginBottom: 24 }}>{title}</h1>
      <div className="card muted">This page is built in Phase {phase}.</div>
    </>
  );
}
