import { createBrowserRouter } from "react-router";
import {
  authMiddleware,
  redirectIfAuthenticated,
} from "../middlewares/authMiddleware";
import Login from "../pages/auth/Login";
import Register from "../pages/auth/Register";
import Profile from "../pages/user/Profile";
import Index from "../pages/employee/Index";
import EmployeeDetails from "../pages/employee/EmployeeDetails";
import CreateEmployee from "../pages/employee/CreateEmployee";
import EditEmployee from "../pages/employee/EditEmployee";
import DeleteEmployee from "../pages/employee/DeleteEmployee";
import App from "../App";

const router = createBrowserRouter([
  {
    Component: App,
    children: [
      {
        path: "/login",
        middleware: [redirectIfAuthenticated],
        Component: Login,
      },
      {
        path: "/register",
        middleware: [redirectIfAuthenticated],
        Component: Register,
      },

      {
        middleware: [authMiddleware],
        children: [
          {
            path: "/profile",
            Component: Profile,
          },
          {
            path: "/",
            Component: Index,
          },
          {
            path: "/employees",
            children: [
              {
                path: ":id",
                Component: EmployeeDetails,
              },
              {
                path: "create",
                Component: CreateEmployee,
              },
              {
                path: ":id/edit",
                Component: EditEmployee,
              },
              {
                path: ":id/delete",
                Component: DeleteEmployee,
              },
            ],
          },
        ],
      },
    ],
  },
]);

export default router;
