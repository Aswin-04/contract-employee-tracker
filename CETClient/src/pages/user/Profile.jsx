import { useEffect, useState } from "react";
import { useNavigate } from "react-router";
import FormField from "../../components/FormField";
import { editProfile } from "../../services/api";
import { useAuth } from "../../context/AuthProvider";

const Profile = () => {
  const navigate = useNavigate();
  const { user, login } = useAuth();

  const [profile, setProfile] = useState({
    firstName: "",
    lastName: "",
    password: "",
  });

  const [error, setError] = useState("");
  const [validationErrors, setValidationErrors] = useState({});
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (user) {
      setProfile({
        firstName: user.firstName || "",
        lastName: user.lastName || "",
        password: "",
      });
    }
  }, [user]);

  const handleChange = (e) => {
    const { name, value } = e.target;

    setProfile((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    setError("");
    setValidationErrors({});
    setLoading(true);

    try {
      const data = await editProfile(profile);

      // If API returns the updated user
      if (data.user) {
        login(data.user);
      }

      navigate("/");
    } catch (error) {
      setError(error.message);
      setValidationErrors(error.validationErrors || {});
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container flex-grow-1 my-5">
      <div className="row">
        <div className="col-12 col-md-8 col-lg-6 mx-auto">
          <form className="card shadow" onSubmit={handleSubmit}>
            <div className="card-header">
              <h3 className="text-primary mb-0">Edit Profile</h3>
            </div>

            <div className="card-body d-flex flex-column gap-3">
              {error && <div className="alert alert-danger mb-0">{error}</div>}

              <FormField
                label="First Name"
                name="firstName"
                type="text"
                value={profile.firstName}
                onChange={handleChange}
                error={validationErrors?.FirstName?.[0]}
                required
              />

              <FormField
                label="Last Name"
                name="lastName"
                type="text"
                value={profile.lastName}
                onChange={handleChange}
                error={validationErrors?.LastName?.[0]}
                required
              />

              <FormField
                label="Password"
                name="password"
                type="password"
                value={profile.password}
                onChange={handleChange}
                error={validationErrors?.Password?.[0]}
                placeholder="Enter new password"
                required
              />
            </div>

            <div className="card-footer d-flex justify-content-end gap-2">
              <button
                type="button"
                className="btn btn-secondary"
                onClick={() => navigate("/")}
              >
                Cancel
              </button>

              <button
                type="submit"
                className="btn btn-primary"
                disabled={loading}
              >
                {loading ? "Saving..." : "Save Changes"}
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default Profile;
