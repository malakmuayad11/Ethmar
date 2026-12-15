import { useState } from "react";
import { Link, useNavigate } from "react-router";
import Label from "../form/Label";
import Input from "../form/input/InputField";
import EyeCloseIcon from "~/assets/icons/EyeCloseIcon";
import EyeIcon from "~/assets/icons/EyeIcon";
import { PASSWORD_REGEX } from "~/utils/validation";
import Alert from "../ui/Alert";
import { addUser } from "~/services/api/users";
import type AddUserDto from "~/types/users/AddUserDto";

export const meta = () => [{ title: "إنشاء حساب" }];

export default function SignUpForm() {
  const [showPassword, setShowPassword] = useState(false);

  const [firstName, setFirstName] = useState("");
  const [firstNameValid, setFirstNameValid] = useState(true);

  const [lastName, setLastName] = useState("");
  const [lastNameValid, setLastNameValid] = useState(true);

  const [telegramUsername, setTelegramUsername] = useState("");
  const [telegramUsernameValid, setTelegramUsernameValid] = useState(true);

  const [password, setPassword] = useState("");
  const [passwordValid, setPasswordValid] = useState(true);

  const [confirmPassword, setConfirmPassword] = useState("");
  const [confirmPasswordValid, setConfirmPasswordValid] = useState(true);

  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState(false);
  const [signingUp, setSigningUp] = useState(false);

  const navigate = useNavigate();

  function validateFields(): boolean {
    const isFirstNameValid =
      firstName.trim() !== "" && firstName.trim().length <= 50;

    const isLastNameValid =
      lastName.trim() !== "" && lastName.trim().length <= 50;

    const isTelegramUsernameValid =
      telegramUsername.trim() !== "" &&
      telegramUsername.trim().length <= 33 &&
      telegramUsername.trim().length >= 3;

    const isPasswordValid = PASSWORD_REGEX.test(password);
    const isConfirmPasswordValid =
      confirmPassword !== "" && confirmPassword === password;

    setFirstNameValid(isFirstNameValid);
    setLastNameValid(isLastNameValid);
    setTelegramUsernameValid(isTelegramUsernameValid);
    setPasswordValid(isPasswordValid);
    setConfirmPasswordValid(isConfirmPasswordValid);

    return (
      isFirstNameValid &&
      isLastNameValid &&
      isPasswordValid &&
      isTelegramUsernameValid &&
      isConfirmPasswordValid
    );
  }

  async function handleSignUp(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();

    setError(null);

    if (!validateFields()) return;

    setSigningUp(true);

    try {
      const result = await addUser({
        firstName: firstName.trim(),
        lastName: lastName.trim(),
        telegramUsername: telegramUsername.trim(),
        password,
      } satisfies AddUserDto);

      if (typeof result === "string") {
        setError(result);
        return;
      }

      // Clear fields
      setFirstName("");
      setLastName("");
      setTelegramUsername("");
      setPassword("");
      setConfirmPassword("");

      // Reset validation
      setFirstNameValid(true);
      setLastNameValid(true);
      setTelegramUsernameValid(true);
      setPasswordValid(true);
      setConfirmPasswordValid(true);

      setSuccess(true);

      setTimeout(() => navigate("/signin"), 4000);
    } catch {
      setError(
        "لقد حدث خطأ ما. بالرجاء معاودة المحاولة أو التواصل مع مشرفة الفعالية.",
      );
    } finally {
      setSigningUp(false);
    }
  }

  return (
    <div
      dir="rtl"
      className="flex min-h-screen w-full items-center justify-center bg-gray-50 px-4 py-8 sm:px-6"
    >
      <section className="w-full max-w-md rounded-2xl bg-white p-6 shadow-sm sm:p-8">
        <div className="mb-6 text-right">
          <h1 className="mb-2 text-xl font-bold text-gray-800 sm:text-2xl">
            فعالية اليوم والليلة
          </h1>

          <h2 className="mb-2 text-lg font-semibold text-gray-800">
            إنشاء حساب
          </h2>
        </div>

        {/* Alerts */}
        {error && (
          <div className="mb-5">
            <Alert
              variant="error"
              title="فشلت عملية التسجيل"
              message="لقد حدث خطأ ما. بالرجاء معاودة المحاولة أو التواصل مع مشرفة الفعالية"
            />
          </div>
        )}

        {success && (
          <div className="mb-5">
            <Alert
              variant="success"
              title="!تم إنشاء الحساب بنجاح"
              message=""
            />
          </div>
        )}

        {/* Form */}
        <form onSubmit={handleSignUp}>
          <div className="space-y-5">
            {/* First and last name */}
            <div className="grid grid-cols-1 gap-5 sm:grid-cols-2">
              <div>
                <Label htmlFor="fname">
                  الاسم الأول
                  <span className="text-error-500">*</span>
                </Label>

                <Input
                  type="text"
                  id="fname"
                  name="fname"
                  value={firstName}
                  placeholder="قومي بإدخال اسمك الأول"
                  hint={
                    !firstNameValid
                      ? "الاسم الأول مطلوب ويجب ألا يتجاوز 50 حرفًا."
                      : undefined
                  }
                  error={!firstNameValid}
                  onChange={(e) => setFirstName(e.target.value)}
                  onBlur={() =>
                    setFirstNameValid(
                      firstName.trim() !== "" && firstName.trim().length <= 50,
                    )
                  }
                />
              </div>

              <div>
                <Label htmlFor="lname">
                  اسم العائلة
                  <span className="text-error-500">*</span>
                </Label>

                <Input
                  type="text"
                  id="lname"
                  name="lname"
                  value={lastName}
                  placeholder="قومي بإدخال اسم العائلة"
                  hint={
                    !lastNameValid
                      ? "اسم العائلة مطلوب ويجب ألا يتجاوز 50 حرفًا."
                      : undefined
                  }
                  error={!lastNameValid}
                  onChange={(e) => setLastName(e.target.value)}
                  onBlur={() =>
                    setLastNameValid(
                      lastName.trim() !== "" && lastName.trim().length <= 50,
                    )
                  }
                />
              </div>
            </div>

            {/* Telegram username */}
            <div>
              <Label htmlFor="telegramUsername">
                معرّف تلجرام
                <span className="text-error-500">*</span>
              </Label>

              <Input
                type="text"
                id="telegramUsername"
                name="telegramUsername"
                value={telegramUsername}
                placeholder="قومي بإدخال معرّف التلجرام الخاص بكِ"
                hint={
                  !telegramUsernameValid ? "معرّف التلجرام مطلوب" : undefined
                }
                error={!telegramUsernameValid}
                onChange={(e) => setTelegramUsername(e.target.value)}
                onBlur={() =>
                  setTelegramUsernameValid(
                    telegramUsername.trim() !== "" &&
                      telegramUsername.trim().length <= 33 &&
                      telegramUsername.length >= 3,
                  )
                }
              />
            </div>

            {/* Password */}
            <div>
              <Label htmlFor="password">
                كلمة المرور
                <span className="text-error-500">*</span>
              </Label>

              <div className="relative">
                <Input
                  id="password"
                  name="password"
                  placeholder="قومي بإدخال كلمة المرور"
                  type={showPassword ? "text" : "password"}
                  value={password}
                  hint={
                    !passwordValid
                      ? "يجب أن تتكون كلمة المرور من 8 أحرف على الأقل، وأن تحتوي على أحرف كبيرة وصغيرة ورقم ورمز خاص."
                      : undefined
                  }
                  error={!passwordValid}
                  onChange={(e) => setPassword(e.target.value)}
                  onBlur={() => setPasswordValid(PASSWORD_REGEX.test(password))}
                />

                <button
                  type="button"
                  onClick={() => setShowPassword((prev) => !prev)}
                  aria-label={
                    showPassword ? "إخفاء كلمة المرور" : "إظهار كلمة المرور"
                  }
                  className={`absolute inset-e-4 top-1/2 z-30 ${
                    passwordValid ? "-translate-y-1/2" : "-translate-y-4/3"
                  } cursor-pointer`}
                >
                  {showPassword ? (
                    <EyeIcon className="size-5 fill-gray-500" />
                  ) : (
                    <EyeCloseIcon className="size-5 fill-gray-500" />
                  )}
                </button>
              </div>
            </div>

            {/* Confirm password */}
            <div>
              <Label htmlFor="confirmPassword">
                تأكيد كلمة المرور
                <span className="text-error-500">*</span>
              </Label>

              <div className="relative">
                <Input
                  id="confirmPassword"
                  name="confirmPassword"
                  placeholder="قومي بإعادة إدخال كلمة المرور"
                  type={showPassword ? "text" : "password"}
                  value={confirmPassword}
                  hint={
                    !confirmPasswordValid
                      ? "يجب أن تتطابق كلمتا المرور."
                      : undefined
                  }
                  error={!confirmPasswordValid}
                  onChange={(e) => setConfirmPassword(e.target.value)}
                  onBlur={() =>
                    setConfirmPasswordValid(
                      confirmPassword !== "" && confirmPassword === password,
                    )
                  }
                />

                <button
                  type="button"
                  onClick={() => setShowPassword((prev) => !prev)}
                  aria-label={
                    showPassword ? "إخفاء كلمة المرور" : "إظهار كلمة المرور"
                  }
                  className={`absolute inset-e-4 top-1/2 z-30 ${
                    confirmPasswordValid
                      ? "-translate-y-1/2"
                      : "translate-y-[-110%]"
                  } cursor-pointer`}
                >
                  {showPassword ? (
                    <EyeIcon className="size-5 fill-gray-500" />
                  ) : (
                    <EyeCloseIcon className="size-5 fill-gray-500" />
                  )}
                </button>
              </div>
            </div>

            {/* Submit button */}
            <div>
              <button
                type="submit"
                disabled={signingUp}
                className="flex w-full items-center justify-center rounded-lg bg-brand-500 px-4 py-3 text-sm font-medium text-white shadow-theme-xs transition hover:bg-brand-600 disabled:cursor-not-allowed disabled:opacity-60"
              >
                {signingUp ? "جارٍ إنشاء الحساب" : "إنشاء حساب"}
              </button>
            </div>
          </div>
        </form>

        {/* Sign-in link */}
        <div className="mt-5">
          <p className="text-center text-sm font-normal text-gray-700">
            هل لديكِ حساب بالفعل؟{" "}
            <Link to="/" className="text-brand-500 hover:text-brand-600">
              قومي بتسجيل الدخول
            </Link>
          </p>
        </div>
      </section>
    </div>
  );
}
