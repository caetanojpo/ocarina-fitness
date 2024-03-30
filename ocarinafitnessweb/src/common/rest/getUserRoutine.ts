export default async function getUserRoutine(id: string) {
  try {
    const response = await fetch(
      `${process.env.URL}/healthRoutine/user/${id}`,
      { cache: "no-store" }
    );

    const routines = await response.json();
    return routines;
  } catch (error) {
    console.log(error);
    return null;
  }
}
