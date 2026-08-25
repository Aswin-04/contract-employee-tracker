import { useState } from "react";
import { useNavigate } from "react-router";
import FormField from "../../components/FormField";
import { createEmployee } from "../../services/api";

const CreateEmployee = () => {
  const navigate = useNavigate();

  const [employee, setEmployee] = useState({
    fullName: "",
    address: "",
    phone: "",
    company: "",
    joinDate: "",
    experience: "",
    careerLevel: "",
    skill: "",
    offShoreStartDate: "",
    offShoreEndDate: "",
  });

  const [error, setError] = useState("");
  const [validationErrors, setValidationErrors] = useState({});

  const handleChange = (e) => {
    const { name, value } = e.target;

    setEmployee((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    setError("");
    setValidationErrors({});

    try {
      await createEmployee(employee);

      navigate("/");
    } catch (error) {
      setError(error.message);
      setValidationErrors(error.validationErrors);
    }
  };

  return (
    <div className="container flex-grow-1 my-5">
      <div className="row">
        <div className="col-12 col-lg-8 mx-auto">
          <form className="card shadow" onSubmit={handleSubmit}>
            <div className="card-header">
              <h3 className="text-primary mb-0">Add Employee</h3>
            </div>

            <div className="card-body d-flex flex-column gap-3">
              {error && <div className="alert alert-danger mb-0">{error}</div>}

              <FormField
                label="Full Name"
                name="fullName"
                type="text"
                value={employee.fullName}
                onChange={handleChange}
                error={validationErrors?.FullName?.[0]}
                required
              />

              <div>
                <label htmlFor="address" className="form-label fw-medium">
                  Address
                </label>

                <textarea
                  id="address"
                  name="address"
                  value={employee.address}
                  onChange={handleChange}
                  className={`form-control ${
                    validationErrors?.Address ? "is-invalid" : ""
                  }`}
                  rows="3"
                  required
                />

                {validationErrors?.Address && (
                  <div className="invalid-feedback">
                    {validationErrors.Address[0]}
                  </div>
                )}
              </div>

              <FormField
                label="Phone"
                name="phone"
                type="tel"
                value={employee.phone}
                onChange={handleChange}
                error={validationErrors?.Phone?.[0]}
                required
              />

              <FormField
                label="Company"
                name="company"
                type="text"
                value={employee.company}
                onChange={handleChange}
                error={validationErrors?.Company?.[0]}
                required
              />

              <FormField
                label="Join Date"
                name="joinDate"
                type="date"
                value={employee.joinDate}
                onChange={handleChange}
                error={validationErrors?.JoinDate?.[0]}
                required
              />

              <FormField
                label="Experience"
                name="experience"
                type="number"
                value={employee.experience}
                onChange={handleChange}
                error={validationErrors?.Experience?.[0]}
                min="1"
                max="99.99"
                step="0.01"
                required
              />

              <FormField
                label="Career Level"
                name="careerLevel"
                type="text"
                value={employee.careerLevel}
                onChange={handleChange}
                error={validationErrors?.CareerLevel?.[0]}
                required
              />

              <FormField
                label="Skill"
                name="skill"
                type="text"
                value={employee.skill}
                onChange={handleChange}
                error={validationErrors?.Skill?.[0]}
                required
              />

              <FormField
                label="Offshore Start Date"
                name="offShoreStartDate"
                type="date"
                value={employee.offShoreStartDate}
                onChange={handleChange}
                error={validationErrors?.OffShoreStartDate?.[0]}
                required
              />

              <FormField
                label="Offshore End Date"
                name="offShoreEndDate"
                type="date"
                value={employee.offShoreEndDate}
                onChange={handleChange}
                error={validationErrors?.OffShoreEndDate?.[0]}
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

              <button type="submit" className="btn btn-primary">
                Create Employee
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default CreateEmployee;
