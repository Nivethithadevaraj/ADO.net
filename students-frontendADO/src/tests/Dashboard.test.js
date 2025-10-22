import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import Dashboard from "../pages/Dashboard";
import axios from "axios";

jest.mock("axios");

const mockTeacherData = [
  {
    userId: 1,
    name: "Alice",
    email: "alice@test.com",
    role: "Student",
    designation: "Intern",
    department: "BCA",
  },
  {
    userId: 2,
    name: "Bob",
    email: "bob@test.com",
    role: "Student",
    designation: "Trainee",
    department: "CS",
  },
];

describe("Dashboard Component", () => {
  beforeEach(() => {
    jest.clearAllMocks();
    localStorage.setItem("token", "fakeToken");
  });

  test("renders Student Profile view", async () => {
    localStorage.setItem("role", "Student");

    axios.get.mockResolvedValueOnce({
      data: {
        userId: 1,
        name: "Nivi",
        email: "nivi@gmail.com",
        role: "Student",
        designation: "BCA",
        dateOfBirth: "2002-05-13",
      },
    });

    render(<Dashboard />);
    expect(await screen.findByText(/Student Profile/i)).toBeInTheDocument();

    const nameElements = await screen.findAllByText(/Nivi/i);
    expect(nameElements.length).toBeGreaterThan(0);
  });

  test("renders Teacher Dashboard with multiple users", async () => {
    localStorage.setItem("role", "Teacher");
    axios.get.mockResolvedValueOnce({ data: mockTeacherData });

    render(<Dashboard />);
    expect(await screen.findByText(/Teacher Dashboard/i)).toBeInTheDocument();

    const aliceElements = await screen.findAllByText(/Alice/i);
    const bobElements = await screen.findAllByText(/Bob/i);
    expect(aliceElements.length).toBeGreaterThan(0);
    expect(bobElements.length).toBeGreaterThan(0);
  });

test("opens Add User dialog on Fab click", async () => {
  localStorage.setItem("role", "Teacher");
  axios.get.mockResolvedValueOnce({ data: mockTeacherData });

  render(<Dashboard />);

  const addButton =
    screen.queryByLabelText(/add/i) ||
    screen.queryByRole("button", { name: /add/i }) ||
    screen.queryByTestId("add-button");

  expect(addButton).toBeInTheDocument();

  fireEvent.click(addButton);

  await waitFor(() => {
    expect(screen.getByText(/Add User/i)).toBeInTheDocument();
  });
});


  test("logs out and redirects to login page", async () => {
    localStorage.setItem("role", "Teacher");
    axios.get.mockResolvedValueOnce({ data: mockTeacherData });

    delete window.location;
    window.location = { href: "" };

    render(<Dashboard />);
    const logoutButton = await screen.findByText(/Logout/i);
    fireEvent.click(logoutButton);

    expect(window.location.href).toBe("/");
  });
});
