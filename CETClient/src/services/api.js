const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;
const getToken = () => localStorage.getItem("token");

class ApiError extends Error {
  constructor(message, status, validationErrors = {}) {
    super(message);
    this.status = status;
    this.validationErrors = validationErrors;
  }
}

export const loginApi = async (email, password) => {
  console.log(API_BASE_URL);
  const response = await fetch(`${API_BASE_URL}/auth/login`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      email,
      password,
    }),
  });

  const data = await response.json();

  if (!response.ok) {
    throw new ApiError(data.message || "", response.status, data.errors || {});
  }

  return data;
};

export const registerApi = async (firstName, lastName, email, password) => {
  const response = await fetch(`${API_BASE_URL}/auth/register`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      firstName,
      lastName,
      email,
      password,
    }),
  });

  const data = await response.json();

  if (!response.ok) {
    throw new ApiError(data.message || "", response.status, data.errors || {});
  }

  return data;
};

export const getEmployees = async () => {
  const token = localStorage.getItem("token");

  const response = await fetch(`${API_BASE_URL}/employee`, {
    method: "GET",
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  const data = await response.json();

  if (!response.ok) {
    throw new ApiError(
      data.message || "Failed to fetch employees",
      response.status,
    );
  }

  return data;
};

export const getEmployeeDetails = async (id) => {
  const token = getToken();
  const response = await fetch(`${API_BASE_URL}/employee/${id}`, {
    method: "GET",
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  const data = await response.json();
  if (!response.ok) {
    throw new ApiError(data.message || "", response.status);
  }

  return data;
};

export const createEmployee = async (employee) => {
  const token = getToken();
  const response = await fetch(`${API_BASE_URL}/employee`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: `Bearer ${token}`,
    },
    body: JSON.stringify(employee),
  });

  const data = await response.json();

  if (!response.ok) {
    throw new ApiError(data.message || "", response.status, data.errors || {});
  }

  return data;
};

export const editEmployee = async (id, employee) => {
  const token = getToken();
  const response = await fetch(`${API_BASE_URL}/employee/${id}`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
      Authorization: `Bearer ${token}`,
    },
    body: JSON.stringify(employee),
  });

  const data = await response.json();

  if (!response.ok) {
    throw new ApiError(data.message || "", response.status, data.errors || {});
  }

  return data;
};

export const deleteEmployee = async (id) => {
  const token = getToken();
  const response = await fetch(`${API_BASE_URL}/employee/${id}`, {
    method: "DELETE",
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  const data = await response.json();

  if (!response.ok) {
    throw new ApiError(data.message || "", response.status, data.errors || {});
  }

  return data;
};

export const editProfile = async (profile) => {
  const token = getToken();

  const response = await fetch(`${API_BASE_URL}/user/profile`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
      Authorization: `Bearer ${token}`,
    },
    body: JSON.stringify(profile),
  });

  const data = await response.json();

  if (!response.ok) {
    throw new ApiError(data.message || "", response.status, data.errors || {});
  }

  return data;
};
