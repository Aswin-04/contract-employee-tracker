import { useEffect, useState } from "react";
import { getEmployees } from "../../services/api";
import { Link } from "react-router";

const Index = () => {
  const [employees, setEmployees] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    const fetchEmployees = async () => {
      try {
        const data = await getEmployees();
        setEmployees(data);
      } catch (error) {
        setError(error.message);
      }
    };

    fetchEmployees();
  }, []);

  return (
    <div className="container flex-grow-1 my-5">
      <div className="mb-4 d-flex flex-column flex-md-row gap-3 justify-content-between align-items-md-center">
        <h3 className="text-body-emphasis mb-0">Employees List</h3>

        <Link className="btn btn-primary fw-medium" to="/employees/create">
          Add Employee
        </Link>
      </div>

      {error && <div className="alert alert-danger">{error}</div>}

      <div className="table-responsive">
        <table className="table table-bordered table-striped table-hover align-middle mb-0">
          <thead>
            <tr className="fw-medium">
              <th>Id</th>
              <th>Fullname</th>
              <th>Company</th>
              <th>Career Level</th>
              <th>Experience</th>
              <th>Actions</th>
            </tr>
          </thead>

          <tbody>
            {employees.map((employee) => (
              <tr key={employee.employeeId}>
                <td>{employee.employeeId}</td>
                <td>{employee.fullName}</td>
                <td>{employee.company}</td>
                <td>{employee.careerLevel}</td>
                <td>{employee.experience}</td>
                <td className="d-flex gap-3">
                  <Link
                    className="btn btn-success btn-sm"
                    to={`/employees/${employee.employeeId}`}
                  >
                    Details
                  </Link>
                  <Link
                    className="btn btn-warning btn-sm"
                    to={`/employees/${employee.employeeId}/edit`}
                  >
                    Edit
                  </Link>
                  <Link
                    className="btn btn-danger btn-sm"
                    to={`/employees/${employee.employeeId}/delete`}
                  >
                    Delete
                  </Link>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default Index;
