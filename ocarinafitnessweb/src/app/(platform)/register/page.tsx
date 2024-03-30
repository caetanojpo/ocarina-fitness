import Button from "@/components/interactive/buttons/Button";
import TextInput from "@/components/interactive/forms/TextInput";
import React from "react";

export default function page() {
  return (
    <main className="h-full w-full flex flex-col gap-10">
      <h2 className="text-[2rem] font-bold mb-8">Register exercise</h2>
      <div className="h-full w-1/2 flex">
        <form className="w-3/4 flex flex-col" action="#">
          <div className="mb-8">
            <label
              htmlFor="base-input"
              className="block mb-2 text-[1.2rem] font-medium text-gray-900 dark:text-white"
            >
              Exercise description
            </label>
            <TextInput />
          </div>
          <div className="mb-8">
            <label
              htmlFor="base-input"
              className="block mb-2 text-[1.2rem] font-medium text-gray-900 dark:text-white"
            >
              Calories burned
            </label>
            <TextInput />
          </div>
          <div className="w-full flex justify-end">
            <Button type="submit" title="Save" />
          </div>
        </form>
      </div>
    </main>
  );
}
