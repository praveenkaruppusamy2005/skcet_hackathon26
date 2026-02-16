import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import Home from './pages/Home';
import PaperPresentation from './pages/PaperPresentation';
import ProjectPresentation from './pages/ProjectPresentation';
import Hackverse from './pages/Hackverse';
import Workshops from './pages/Workshops';

function App() {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/events/paper-presentation" element={<PaperPresentation />} />
        <Route path="/events/project-presentation" element={<ProjectPresentation />} />
        <Route path="/events/hackverse" element={<Hackverse />} />
        <Route path="/events/workshops" element={<Workshops />} />
      </Routes>
    </Router>
  );
}

export default App;
