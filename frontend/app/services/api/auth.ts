import type { LoginResponseDto } from "~/types/auth/loginResponseDto";
import { removeAccessToken, setAccessToken } from "../sessionStorage/auth";
import { removeRefreshToken, setRefreshToken } from "../localStorage/auth";
import { getCurrentUser, removeCurrentUser } from "../localStorage/users";
import type { LogoutDto } from "~/types/auth/LogoutDto";
import { BASE_URL } from "./main";

export async function login(
  telegramUsername: string,
  password: string,
): Promise<LoginResponseDto | string> {
  const url = new URL("auth/login", BASE_URL);

  const options: RequestInit = {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      telegramUsername,
      password,
    }),
  };

  try {
    const response = await fetch(url, options);

    if (response.status === 401 || response.status === 404) {
      return "Invalid Credentials.";
    }

    if (!response.ok) {
      throw new Error(`HTTP error! Status: ${response.status}`);
    }

    return await response.json();
  } catch (error) {
    console.error("Login error:", error);
    return "An error occurred. Please try again later.";
  }
}

export async function refreshAccessToken(): Promise<
  { accessToken: string; refreshToken: string } | string
> {
  try {
    const refreshToken = localStorage.getItem("refreshToken");
    const userId = getCurrentUser();

    if (!refreshToken || !userId) {
      return "Session expired. Please sign in again.";
    }

    const response = await fetch(new URL("auth/refresh", BASE_URL), {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        refreshToken,
        userId,
      }),
    });

    if (response.status === 401) {
      removeAccessToken();
      removeRefreshToken();
      removeCurrentUser();
      return "Session expired. Please sign in again.";
    }

    if (!response.ok) {
      throw new Error(`HTTP error! Status: ${response.status}`);
    }

    const data = await response.json();

    setAccessToken(data.accessToken);
    setRefreshToken(data.refreshToken);

    return data;
  } catch (error) {
    console.error("Refresh token error:", error);

    return "An error occurred. Please try again later.";
  }
}

export async function logout(logoutDto: LogoutDto): Promise<boolean | string> {
  try {
    const response = await fetch(new URL("auth/logout", BASE_URL), {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        email: logoutDto.email,
        refreshToken: logoutDto.refreshToken,
      }),
    });

    if (response.status === 401) {
      removeAccessToken();
      removeRefreshToken();
      removeCurrentUser();
      return "Session expired. Please sign in again.";
    }

    if (!response.ok) {
      throw new Error(`HTTP error! Status: ${response.status}`);
    }

    return (await response.json()) as boolean;
  } catch (error) {
    console.error("Logout error:", error);
    return "An error occurred. Please try again later.";
  }
}
