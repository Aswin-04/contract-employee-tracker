import { useState } from "react";
import FormField from "../../components/FormField";
import { Link, useNavigate } from "react-router";
import { registerApi } from "../../services/api";

const Register = () => {
  const navigate = useNavigate();

  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const [error, setError] = useState("");
  const [validationErrors, setValidationErrors] = useState({});

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const data = await registerApi(firstName, lastName, email, password);
      navigate("/login");
    } catch (error) {
      setError(error.message);
      setValidationErrors(error.validationErrors);
    }
  };

  return (
    <div className=" py-5 container d-flex flex-grow-1 justify-content-center align-items-center">
      <div className="row flex-grow-1">
        <div className="col-12 col-md-6 col-lg-4 mx-auto">
          <form className="card" onSubmit={handleSubmit}>
            <div className=" card-header text-center">
              <h3 className="mb-0 text-primary">Register</h3>
            </div>
            <div className=" card-body d-flex flex-column gap-3">
              {error && <div className=" alert alert-danger mb-0">{error}</div>}
              <FormField
                label={"First Name"}
                name={"firstName"}
                type={"text"}
                error={validationErrors?.FirstName?.[0]}
                value={firstName}
                placeholder={"Enter your first name"}
                onChange={(e) => setFirstName(e.target.value)}
                required
              />
              <FormField
                label={"Last Name"}
                name={"lastName"}
                type={"text"}
                error={validationErrors?.LastName?.[0]}
                value={lastName}
                placeholder={"Enter your last name"}
                onChange={(e) => setLastName(e.target.value)}
                required
              />
              <FormField
                label={"Email"}
                name={"email"}
                type={"email"}
                error={validationErrors?.Email?.[0]}
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                required
              />
              <FormField
                label={"Password"}
                name={"password"}
                type={"password"}
                error={validationErrors?.Password?.[0]}
                value={password}
                onChange={(e) => setPassword(e.target.value)}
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
                  Already have an account?
                </p>
                <Link to={"/login"} className="w-100 btn btn-outline-primary">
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

export default Register;
