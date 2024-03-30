export default async function getAllHealthRoutines() {
  try {
    const response = await fetch(`${process.env.URL}/healthRoutine`, {
      cache: "no-store",
    });

    const routines = await response.json();

    await routines.map(async (routine: any) => {
      const userResponse = await fetch(
        `${process.env.URL}/user/${routine.userId}`,
        { cache: "no-store" }
      );
      const user = await userResponse.json();
      routine.username = user.userName;

      routine.consecutive = user.consecutiveDays;
    });

    return routines;
  } catch (error) {
    console.log(error);
    return null;
  }
}
