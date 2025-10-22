import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import Login from "../pages/login";
import axios from "axios";

jest.mock("axios");
window.alert = jest.fn();

describe("Login Component", () => {
  beforeEach(() => {
    jest.clearAllMocks();
    delete window.location;
    window.location = { href: "" };
  });

  test("renders login form", () => {
    render(<Login />);
    expect(screen.getByLabelText(/Email/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/Password/i)).toBeInTheDocument();
    expect(screen.getByRole("button", { name: /login/i })).toBeInTheDocument();
  });

  test("shows error on failed login", async () => {
    axios.post.mockRejectedValueOnce({});
    render(<Login />);

    fireEvent.change(screen.getByLabelText(/Email/i), {
      target: { value: "wrong@example.com" },
    });
    fireEvent.change(screen.getByLabelText(/Password/i), {
      target: { value: "wrongpass" },
    });
    fireEvent.click(screen.getByRole("button", { name: /login/i }));

    expect(await screen.findByText(/Invalid email or password/i)).toBeInTheDocument();
  });

  test("redirects to dashboard on successful login", async () => {
    axios.post.mockResolvedValueOnce({
      data: { token: "fakeToken", role: "Teacher" },
    });
    render(<Login />);

    fireEvent.change(screen.getByLabelText(/Email/i), {
      target: { value: "user@example.com" },
    });
    fireEvent.change(screen.getByLabelText(/Password/i), {
      target: { value: "12345" },
    });
    fireEvent.click(screen.getByRole("button", { name: /login/i }));

    await waitFor(() => expect(window.location.href).toBe("/dashboard"));
  });
});
