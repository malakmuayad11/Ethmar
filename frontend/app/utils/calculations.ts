export function getPassedDays(startDate: string): number {
  const [year, month, day] = startDate.split("-").map(Number);

  const start = new Date(year, month - 1, day);
  start.setHours(0, 0, 0, 0);

  const today = new Date();
  today.setHours(0, 0, 0, 0);

  const difference = today.getTime() - start.getTime();

  if (difference < 0) return 0;

  return Math.floor(difference / (1000 * 60 * 60 * 24)) + 1;
}
