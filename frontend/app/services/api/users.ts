import type AddUserDto from "~/types/users/AddUserDto";
import { BASE_URL } from "./main";

export async function addUser(user: AddUserDto): Promise<string | number> {
  const url = new URL("users", BASE_URL);

  try {
    const response = await fetch(url, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        Accept: "application/json",
      },
      body: JSON.stringify({
        firstName: user.firstName,
        lastName: user.lastName,
        telegramUsername: user.telegramUsername,
        password: user.password,
      }),
    });

    if (response.status === 400) {
      return "Telegram Username already registered! Sign In instead.";
    }

    if (!response.ok) {
      throw new Error(`HTTP error! Status: ${response.status}`);
    }
    console.log(response);

    return await response.json();
  } catch (error) {
    console.error("Failed to register user:", error);
    return "An error occurred. Please try again later.";
  }
}
