import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import { within } from "@testing-library/react";
import Register from "../pages/Register";
import axios from "axios";

jest.mock("axios");

describe("Register Component", () => {
  beforeEach(() => {
    jest.clearAllMocks();
  });

  test("renders registration form", () => {
    render(<Register />);
    expect(screen.getByLabelText(/Full Name/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/Email/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/Password/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/Date of Birth/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/Role/i)).toBeInTheDocument();
  });

  test("successful registration shows success message", async () => {
    axios.post.mockResolvedValueOnce({ data: {} });
    render(<Register />);

    fireEvent.change(screen.getByLabelText(/Full Name/i), {
      target: { value: "John Doe" },
    });
    fireEvent.change(screen.getByLabelText(/Email/i), {
      target: { value: "john@example.com" },
    });
    fireEvent.change(screen.getByLabelText(/Password/i), {
      target: { value: "12345" },
    });

// open the dropdown
fireEvent.mouseDown(screen.getByLabelText(/Role/i));

// select an option
const listbox = within(screen.getByRole("listbox"));
fireEvent.click(listbox.getByText(/Student/i));

    fireEvent.change(screen.getByLabelText(/Date of Birth/i), {
      target: { value: "2002-05-13" },
    });

    fireEvent.click(screen.getByRole("button", { name: /register/i }));

    expect(await screen.findByText(/Registration successful/i)).toBeInTheDocument();
  });

  test("shows error on registration failure", async () => {
    axios.post.mockRejectedValueOnce({});
    render(<Register />);

    fireEvent.change(screen.getByLabelText(/Full Name/i), {
      target: { value: "Jane Doe" },
    });
    fireEvent.change(screen.getByLabelText(/Email/i), {
      target: { value: "jane@example.com" },
    });
    fireEvent.change(screen.getByLabelText(/Password/i), {
      target: { value: "12345" },
    });

// open dropdown
fireEvent.mouseDown(screen.getByLabelText(/Role/i));

// select “Teacher” from list
const listbox = within(screen.getByRole("listbox"));
fireEvent.click(listbox.getByText(/Teacher/i));

    fireEvent.click(screen.getByRole("button", { name: /register/i }));

    expect(await screen.findByText(/Registration failed/i)).toBeInTheDocument();
  });
});
