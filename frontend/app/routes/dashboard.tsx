import { Outlet } from "react-router";
import DashboardHeader from "~/components/layout/Header";

export default function Dashboard() {
  return (
    <>
      <DashboardHeader />
      <Outlet />
    </>
  );
}
