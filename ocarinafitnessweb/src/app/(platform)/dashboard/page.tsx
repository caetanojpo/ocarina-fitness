import getAllHealthRoutines from "@/common/rest/getAllHealthRoutines";
import getUserRoutine from "@/common/rest/getUserRoutine";
import getRoutesData from "@/common/utils/requestData";
import DailyCard from "@/components/cards/DailyCard";
import InfoCards from "@/components/cards/InfoCards";
import Container from "@/components/containers/Container";
import CaloriesBurnedTable from "@/components/table/CaloriesBurnedTable";
import ConsecutiveDaysTable from "@/components/table/ConsecutiveDaysTable";
import FitnessRoutineTable from "@/components/table/FitnessRoutineTable";
import React from "react";

export default async function Page() {
  const routinesData = await getAllHealthRoutines();
  const user = await getRoutesData("user");
  const userRoutine = await getUserRoutine(user.id);

  const fitnessRoutine = {
    th: ["Exercise", "Calories", "Date"],
    data: userRoutine.exercises,
  };
  const caloriesBurned = {
    th: ["Name", "Calories"],
    data: routinesData,
  };
  const consecutiveDays = {
    th: ["Name", "Days"],
    data: routinesData,
  };
  return (
    <>
      <main className="h-full w-full flex flex-col gap-10">
        <section className="h-full lg:h-1/2 w-full flex gap-14 justify-between flex-col lg:flex-row">
          <div className="h-full w-full lg:-1/4 lg:min-w-[550px] flex flex-col gap-20">
            <div className="h-full w-full flex gap-20 flex-col lg:flex-row">
              <InfoCards
                bg="rgba(0, 255, 163, 0.2)"
                icon="fluent-mdl2:calories"
                value={userRoutine.totalCaloriesBurned}
                title="Calories burned today"
              />
              <InfoCards
                bg="rgba(237, 181, 24, 0.2)"
                icon="mdi:calendar-star"
                value={user.consecutiveDays}
                title="Consecutive days"
              />
            </div>
            <DailyCard data={userRoutine.minimumAchieved} />
          </div>
          <div className="w-full lg:w-3/4 h-full flex">
            <Container>
              <div className="h-full w-full flex flex-col gap-8">
                <h3 className="text-[1.8rem] font-bold">Fitness Routine</h3>
                <FitnessRoutineTable
                  th={fitnessRoutine.th}
                  data={fitnessRoutine.data}
                />
              </div>
            </Container>
          </div>
        </section>
        <section className="h-full lg:h-1/2 w-full flex gap-6 justify-between flex-col lg:flex-row">
          <div className="w-full lg:w-1/2 h-full flex">
            <Container>
              <div className="h-full w-full flex flex-col gap-8">
                <h3 className="text-[1.8rem] font-bold">
                  Leaderboard for total calories burned
                </h3>
                <CaloriesBurnedTable
                  th={caloriesBurned.th}
                  data={caloriesBurned.data}
                  user={user.userName}
                />
              </div>
            </Container>
          </div>
          <div className="w-full lg:w-1/2 h-full flex">
            <Container>
              <div className="h-full w-full flex flex-col gap-8">
                <h3 className="text-[1.8rem] font-bold">
                  Leaderboard for consecutive days
                </h3>

                <ConsecutiveDaysTable
                  th={consecutiveDays.th}
                  data={consecutiveDays.data}
                  user={user.userName}
                />
              </div>
            </Container>
          </div>
        </section>
      </main>
    </>
  );
}
