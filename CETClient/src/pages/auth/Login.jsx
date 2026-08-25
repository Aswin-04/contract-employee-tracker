import { Link, useNavigate } from "react-router";
import FormField from "../../components/FormField";
import { useAuth } from "../../context/AuthProvider";
import { loginApi } from "../../services/api";
import { useState } from "react";

const Login = () => {
  const navigate = useNavigate();
  const { login } = useAuth();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const [error, setError] = useState("");
  const [validationErrors, setValidationErrors] = useState({});

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      const data = await loginApi(email, password);
      localStorage.setItem("token", data.token);
      localStorage.setItem("user", JSON.stringify(data.user));
      login(data.user);
      navigate("/");
    } catch (error) {
      setError(error?.message);
      setValidationErrors(error.validationErrors);
    }
  };

  return (
    <div className="py-5 container flex-grow-1 d-flex justify-content-center align-items-center">
      <div className="row w-100">
        <div className="mx-auto col-12 col-md-6 col-lg-4">
          <form className="card shadow" onSubmit={handleSubmit}>
            <div className="card-header text-center">
              <h3 className="mb-0 text-primary">Login</h3>
            </div>
            <div className="card-body py-3 d-flex flex-column gap-3">
              {error && <div className="alert alert-danger mb-0">{error}</div>}
              <FormField
                label={"Email"}
                name={"email"}
                type={"email"}
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                error={validationErrors?.Email?.[0]}
                required
              />
              <FormField
                label={"Password"}
                name={"password"}
                type={"password"}
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                error={validationErrors?.Password?.[0]}
                required
              />
              <div className="">
                <button
                  type="submit"
                  className="mb-3 w-100 btn btn-primary fw-medium"
                >
                  Submit
                </button>
                <p className="mb-2 text-center small text-muted">
                  Didn't have an account?
                </p>
                <Link
                  to={"/register"}
                  className="w-100 btn btn-outline-primary"
                >
                  Register
                </Link>
              </div>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default Login;
