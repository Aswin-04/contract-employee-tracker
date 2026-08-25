import { useEffect, useState } from "react";
import { Link, useParams } from "react-router";
import { getEmployeeDetails } from "../../services/api";
import FormField from "../../components/FormField";

const EmployeeDetails = () => {
  const { id } = useParams();

  const [employee, setEmployee] = useState(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchEmployee = async () => {
      try {
        const data = await getEmployeeDetails(id);
        setEmployee(data);
      } catch (error) {
        setError(error.message);
      } finally {
        setLoading(false);
      }
    };

    fetchEmployee();
  }, [id]);

  if (loading) {
    return (
      <div className="container flex-grow-1 my-5">
        <div className="text-center">Loading employee...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="container flex-grow-1 my-5">
        <div className="alert alert-danger">{error}</div>

        <Link to="/" className="btn btn-secondary">
          Back
        </Link>
      </div>
    );
  }

  return (
    <div className="container flex-grow-1 my-5">
      <div className="row">
        <div className="col-12 col-lg-8 mx-auto">
          <div className="card shadow">
            <div className="card-header">
              <h3 className="text-primary mb-0">Employee Details</h3>
            </div>

            <div className="card-body d-flex flex-column gap-3">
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
                readOnly
              />

              <div>
                <label htmlFor="address" className="form-label fw-medium">
                  Address
                </label>

                <textarea
                  id="address"
                  name="address"
                  value={employee.address}
                  className="form-control"
                  rows="3"
                  readOnly
                />
              </div>

              <FormField
                label="Phone"
                name="phone"
                type="tel"
                value={employee.phone}
                readOnly
              />

              <FormField
                label="Company"
                name="company"
                type="text"
                value={employee.company}
                readOnly
              />

              <FormField
                label="Join Date"
                name="joinDate"
                type="date"
                value={employee.joinDate?.split("T")[0] || ""}
                readOnly
              />

              <FormField
                label="Experience"
                name="experience"
                type="number"
                value={employee.experience}
                readOnly
              />

              <FormField
                label="Career Level"
                name="careerLevel"
                type="text"
                value={employee.careerLevel}
                readOnly
              />

              <FormField
                label="Skill"
                name="skill"
                type="text"
                value={employee.skill}
                readOnly
              />

              <FormField
                label="Offshore Start Date"
                name="offShoreStartDate"
                type="date"
                value={employee.offShoreStartDate?.split("T")[0] || ""}
                readOnly
              />

              <FormField
                label="Offshore End Date"
                name="offShoreEndDate"
                type="date"
                value={employee.offShoreEndDate?.split("T")[0] || ""}
                readOnly
              />
            </div>

            <div className="card-footer d-flex justify-content-end gap-2">
              <Link to="/" className="btn btn-secondary">
                Back
              </Link>

              <Link to={`/employees/${id}/edit`} className="btn btn-primary">
                Edit Employee
              </Link>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default EmployeeDetails;
