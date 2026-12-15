import Label from "~/components/form/Label";
import Input from "~/components/form/input/InputField";
import Button from "../ui/Button";
import EyeCloseIcon from "~/assets/icons/EyeCloseIcon";
import EyeIcon from "~/assets/icons/EyeIcon";
import { useContext, useState } from "react";
import { Link, useNavigate, useNavigation } from "react-router";
import { login } from "~/services/api/auth";
import Alert from "../ui/Alert";
import { setCurrentUser } from "~/services/localStorage/users";
import { AuthContext } from "~/context/AuthContext";
import type { LoginResponseDto } from "~/types/auth/loginResponseDto";
import { setRefreshToken } from "~/services/localStorage/auth";
import { setAccessToken } from "~/services/sessionStorage/auth";
import Loading from "../ui/Loading";

export default function SignInForm() {
  const [showPassword, setShowPassword] = useState(false);
  const [telegramUsername, setTelegramUsername] = useState<string>("");
  const [telegramUsernameValid, setTelegramUsernameValid] =
    useState<boolean>(true);

  const [password, setPassword] = useState<string>("");
  const [passwordValid, setPasswordValid] = useState<boolean>(true);

  const [error, setError] = useState<string | null>(null);
  const [signingIn, setSigningIn] = useState<boolean>(false);

  const navigator = useNavigate();
  const navigation = useNavigation();
  const setCurrentUserId = useContext(AuthContext)?.setCurrentUserId;

  function validateFields() {
    return password !== "" && telegramUsername !== "";
  }

  async function handleSignIn(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();

    if (!validateFields()) {
      setTelegramUsernameValid(telegramUsername !== "");
      setPasswordValid(password !== "");
      setSigningIn(false);
      return;
    }

    setError(null);
    setSigningIn(true);

    const result: string | LoginResponseDto = await login(
      telegramUsername,
      password,
    );

    if (typeof result === "string") {
      setError(result);
      setSigningIn(false);
      return;
    }

    setTelegramUsername("");
    setPassword("");

    setTelegramUsernameValid(true);
    setPasswordValid(true);

    setError(null);
    setSigningIn(false);

    setCurrentUser(result.userId);
    setAccessToken(result.accessToken);
    setRefreshToken(result.refreshToken);
    setCurrentUserId?.(result.userId);

    navigator("/dashboard");
  }

  return (
    <>
      {navigation.state === "loading" && <Loading />}
      <div className="flex min-h-screen w-full items-center justify-center bg-[radial-gradient(ellipse_at_center,_#f0eaff_0%,_#faf8ff_45%,_#ffffff_80%)] px-4 py-10">
        <section
          dir="rtl"
          className="w-full max-w-lg rounded-2xl border border-brand-100 bg-white/95 px-6 py-10 shadow-sm sm:px-10 sm:py-12"
        >
          <div className="w-full max-w-md">
            {/* Heading */}
            <div className="mb-8">
              <h1 className="mb-6 text-center text-2xl font-bold text-brand-500">
                أعمال اليوم والليلة
              </h1>

              <h2 className="mb-2 text-title-sm font-semibold text-gray-800 sm:text-title-md">
                تسجيل الدخول
              </h2>

              <p className="text-sm text-gray-500">
                سجّلي الدخول إلى حسابكِ لمتابعة أعمال اليوم والليلة.
              </p>
            </div>

            {/* Error alert */}
            {error && (
              <div className="mb-5">
                <Alert
                  variant="error"
                  title="فشل تسجيل الدخول"
                  message="البيانات غير صحيحة"
                />
              </div>
            )}

            {/* Form */}
            <form onSubmit={handleSignIn}>
              <div className="space-y-5">
                {/* Telegram Username */}
                <div>
                  <Label htmlFor="telegramUsername">
                    معرّف التلجرام <span className="text-error-500">*</span>
                  </Label>

                  <Input
                    id="telegramUsername"
                    placeholder="أدخلي معرّف التلجرام @username"
                    value={telegramUsername}
                    onChange={(e) => setTelegramUsername(e.target.value)}
                    hint={
                      !telegramUsernameValid
                        ? "يرجى إدخال معرّف التلجرام."
                        : undefined
                    }
                    error={!telegramUsernameValid}
                    onBlur={() =>
                      setTelegramUsernameValid(telegramUsername !== "")
                    }
                  />
                </div>

                {/* Password */}
                <div>
                  <Label htmlFor="password">
                    كلمة المرور <span className="text-error-500">*</span>
                  </Label>

                  <div className="relative">
                    <Input
                      type={showPassword ? "text" : "password"}
                      placeholder="أدخلي كلمة المرور"
                      id="password"
                      value={password}
                      onChange={(e) => setPassword(e.target.value)}
                      hint={
                        !passwordValid ? "يرجى إدخال كلمة المرور." : undefined
                      }
                      error={!passwordValid}
                      onBlur={() => setPasswordValid(password !== "")}
                    />

                    <button
                      type="button"
                      onClick={() => setShowPassword(!showPassword)}
                      aria-label={
                        showPassword ? "إخفاء كلمة المرور" : "إظهار كلمة المرور"
                      }
                      className="absolute inset-e-4 top-1/2 z-30 -translate-y-1/2 cursor-pointer"
                    >
                      {showPassword ? (
                        <EyeIcon className="size-5 fill-gray-500" />
                      ) : (
                        <EyeCloseIcon className="size-5 fill-gray-500" />
                      )}
                    </button>
                  </div>
                </div>

                {/* Forgot password */}
                <div className="flex items-center justify-between">
                  <p className="text-sm text-brand-500 hover:text-brand-600">
                    في حال نسيان كلمة المرور، بالرجاء التواصل مع مشرفة الفعالية!
                  </p>
                  {/* <Link
                    to="/reset-password"
                    className="text-sm text-brand-500 hover:text-brand-600"
                  >
                    نسيتِ كلمة المرور؟
                  </Link> */}
                </div>

                {/* Submit button */}
                <div>
                  <Button className="w-full" size="md" disabled={signingIn}>
                    {signingIn ? "جارٍ تسجيل الدخول..." : "تسجيل الدخول"}
                  </Button>
                </div>
              </div>
            </form>

            {/* Sign-up link */}
            <div className="mt-5">
              <p className="text-center text-sm font-normal text-gray-700 sm:text-start">
                ليس لديكِ حساب؟{" "}
                <Link
                  to="/signup"
                  className="text-brand-500 hover:text-brand-600"
                >
                  إنشاء حساب
                </Link>
              </p>
            </div>
          </div>
        </section>
      </div>
    </>
  );
}
