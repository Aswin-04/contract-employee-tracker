import { Link, useNavigate } from "react-router";
import { useAuth } from "../context/AuthProvider";

const Navbar = () => {
  const { user, isAuthenticated } = useAuth();
  return (
    <nav className="navbar navbar-expand-md  shadow">
      <div className=" container ">
        <Link className=" navbar-brand fw-bolder fs-3 text-primary " to={"/"}>
          CETApp
        </Link>
        <button
          className=" navbar-toggler px-1"
          type="button"
          data-bs-toggle="collapse"
          data-bs-target="#navbarContent"
        >
          <span className=" navbar-toggler-icon small"></span>
        </button>
        <div className=" collapse navbar-collapse" id="navbarContent">
          <ul className=" navbar-nav ms-auto">
            {isAuthenticated ? (
              <>
                <NavbarLink to={"/profile"} text="Edit Profile"></NavbarLink>
                <li className=" nav-link">
                  <LogoutBtn />
                </li>
              </>
            ) : (
              <>
                <NavbarLink to={"/register"} text="Register"></NavbarLink>
                <NavbarLink to={"/login"} text="Login"></NavbarLink>
              </>
            )}
          </ul>
        </div>
      </div>
    </nav>
  );
};

const NavbarLink = ({ to, text }) => {
  return (
    <li className=" nav-link">
      <Link className="btn btn-primary fw-medium" to={to}>
        {text}
      </Link>
    </li>
  );
};

const LogoutBtn = () => {
  const { logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    localStorage.removeItem("token");
    logout();
    navigate("/login");
  };

  return (
    <button className="btn btn-danger fw-medium" onClick={handleLogout}>
      Logout
    </button>
  );
};

export default Navbar;
