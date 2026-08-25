import { useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router";
import { deleteEmployee, getEmployeeDetails } from "../../services/api";

const DeleteEmployee = () => {
  const { id } = useParams();
  const navigate = useNavigate();

  const [employee, setEmployee] = useState(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [deleting, setDeleting] = useState(false);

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

  const handleDelete = async () => {
    setError("");
    setDeleting(true);

    try {
      await deleteEmployee(id);
      navigate("/");
    } catch (error) {
      setError(error.message);
      setDeleting(false);
    }
  };

  if (loading) {
    return (
      <div className="container flex-grow-1 my-5">
        <div className="text-center">Loading employee...</div>
      </div>
    );
  }

  if (error && !employee) {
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
              <h3 className="text-danger mb-1">Delete Employee</h3>
              <small className="text-body-secondary">
                Review the employee details before continuing.
              </small>
            </div>

            <div className="card-body">
              {error && <div className="alert alert-danger">{error}</div>}

              <div className="alert alert-warning">
                <strong>Warning:</strong> You are about to permanently delete
                this employee. This action cannot be undone.
              </div>

              <div className="row g-3">
                <Detail label="Employee ID" value={id} />

                <Detail label="Full Name" value={employee.fullName} />

                <Detail label="Company" value={employee.company} />

                <Detail label="Phone" value={employee.phone} />

                <Detail label="Career Level" value={employee.careerLevel} />

                <Detail
                  label="Experience"
                  value={`${employee.experience} years`}
                />

                <Detail label="Skill" value={employee.skill} />

                <Detail
                  label="Join Date"
                  value={formatDate(employee.joinDate)}
                />

                <Detail label="Address" value={employee.address} fullWidth />

                <Detail
                  label="Offshore Start Date"
                  value={formatDate(employee.offShoreStartDate)}
                />

                <Detail
                  label="Offshore End Date"
                  value={formatDate(employee.offShoreEndDate)}
                />
              </div>
            </div>

            <div className="card-footer d-flex flex-column flex-sm-row justify-content-end gap-2">
              <Link to={`/employees/${id}`} className="btn btn-secondary">
                Cancel
              </Link>

              <button
                type="button"
                className="btn btn-danger"
                onClick={handleDelete}
                disabled={deleting}
              >
                {deleting ? "Deleting..." : "Yes, Delete Employee"}
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

const Detail = ({ label, value, fullWidth = false }) => {
  return (
    <div className={fullWidth ? "col-12" : "col-12 col-md-6"}>
      <div className="border rounded p-3 h-100">
        <div className="small text-body-secondary fw-medium mb-1">{label}</div>

        <div className="fw-medium text-break">{value || "-"}</div>
      </div>
    </div>
  );
};

const formatDate = (date) => {
  if (!date) return "-";

  return new Date(date).toLocaleDateString("en-IN", {
    day: "2-digit",
    month: "short",
    year: "numeric",
  });
};

export default DeleteEmployee;
