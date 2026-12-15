import { NavLink } from "react-router";

const tabs = [
  { title: "الرئيسية", path: "/dashboard" },
  { title: "السجل", path: "/dashboard/history" },
  { title: "خريطة اليوم", path: "/dashboard/map" },
  { title: "الإعدادات", path: "/dashboard/settings" },
];

export default function DashboardHeader() {
  return (
    <header
      dir="rtl"
      className="w-full border-b border-gray-200 bg-white px-4 pt-6 sm:px-6 lg:px-8"
    >
      <div className="mx-auto max-w-7xl">
        {/* Title */}
        <div className="mb-6">
          <h1 className="text-2xl font-bold text-gray-800">
            أعمال اليوم والليلة
          </h1>
          <p className="mt-1 text-sm text-gray-500">
            تابعي أعمالكِ ونظّمي يومكِ بسهولة.
          </p>
        </div>

        {/* Navigation tabs */}
        <nav className="flex gap-2 overflow-x-auto scrollbar-hide">
          {tabs.map((tab) => (
            <NavLink
              key={tab.path}
              to={tab.path}
              end={tab.path === "/dashboard"}
              className={({ isActive }) =>
                `shrink-0 whitespace-nowrap rounded-t-lg border-b-2 px-5 py-3 text-sm font-medium transition-colors ${
                  isActive
                    ? "border-brand-500 bg-brand-50 text-brand-600"
                    : "border-transparent text-gray-500 hover:bg-gray-50 hover:text-gray-800"
                }`
              }
            >
              {tab.title}
            </NavLink>
          ))}
        </nav>
      </div>
    </header>
  );
}
