import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router";
import FormField from "../../components/FormField";
import { getEmployeeDetails, editEmployee } from "../../services/api";

const EditEmployee = () => {
  const { id } = useParams();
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
  const [loading, setLoading] = useState(true);

  // Fetch existing employee
  useEffect(() => {
    const fetchEmployee = async () => {
      try {
        const data = await getEmployeeDetails(id);

        setEmployee({
          fullName: data.fullName,
          address: data.address,
          phone: data.phone,
          company: data.company,
          joinDate: data.joinDate?.split("T")[0] || "",
          experience: data.experience,
          careerLevel: data.careerLevel,
          skill: data.skill,
          offShoreStartDate: data.offShoreStartDate?.split("T")[0] || "",
          offShoreEndDate: data.offShoreEndDate?.split("T")[0] || "",
        });
      } catch (error) {
        setError(error.message);
      } finally {
        setLoading(false);
      }
    };

    fetchEmployee();
  }, [id]);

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
      await editEmployee(id, employee);

      navigate(`/employees/${id}`);
    } catch (error) {
      setError(error.message);
      setValidationErrors(error.validationErrors);
    }
  };

  if (loading) {
    return (
      <div className="container flex-grow-1 my-5">
        <div className="text-center">Loading employee...</div>
      </div>
    );
  }

  return (
    <div className="container flex-grow-1 my-5">
      <div className="row">
        <div className="col-12 col-lg-8 mx-auto">
          <form className="card shadow" onSubmit={handleSubmit}>
            <div className="card-header">
              <h3 className="text-primary mb-0">Edit Employee</h3>
            </div>

            <div className="card-body d-flex flex-column gap-3">
              {error && <div className="alert alert-danger mb-0">{error}</div>}
              <FormField
                label="Employee Id"
                name="employeeId"
                type="number"
                value={id}
                readOnly
              />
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
                onClick={() => navigate(`/employees/${id}`)}
              >
                Cancel
              </button>

              <button type="submit" className="btn btn-primary">
                Save Changes
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default EditEmployee;
