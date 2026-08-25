import { redirect } from "react-router";

export const authMiddleware = () => {
  const token = localStorage.getItem("token");
  if (!token) {
    throw redirect("/login");
  }
};

export const redirectIfAuthenticated = () => {
  const token = localStorage.getItem("token");
  if (token) {
    throw redirect("/");
  }
};
