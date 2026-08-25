import Footer from "./components/Footer";
import Navbar from "./components/Navbar";
import { Outlet } from "react-router";

const App = () => {
  return (
    <div className="d-flex flex-column min-vh-100">
      <Navbar />
      <main className="d-flex flex-column flex-grow-1">
        <Outlet />
      </main>
      <Footer />
    </div>
  );
};

export default App;
