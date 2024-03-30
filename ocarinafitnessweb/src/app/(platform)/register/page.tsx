"use client";

import Button from "@/components/interactive/buttons/Button";
import TextInput from "@/components/interactive/forms/TextInput";
import React, { useState } from "react";

export default function Page() {
  const [formData, setFormData] = useState({
    name: "",
    calories: 0,
  });

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prevData) => ({
      ...prevData,
      [name]: value,
    }));
  };

  const handleFormSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    const body = {
      name: formData.name,
      calories: formData.calories,
    };

    const createUser = await fetch(`/api/register/exercise`, {
      method: "POST",
      body: JSON.stringify(body),
    });

    setFormData({
      name: "",
      calories: 0,
    });
  };

  return (
    <main className="h-full w-full flex flex-col gap-10">
      <h2 className="text-[2rem] font-bold mb-8">Register exercise</h2>
      <div className="h-full w-full lg:w-1/2 flex">
        <form
          className="w-full lg:w-3/4 flex flex-col"
          action="#"
          onSubmit={handleFormSubmit}
        >
          <div className="mb-8">
            <label
              htmlFor="base-input"
              className="block mb-2 text-[1.2rem] font-medium text-gray-900 dark:text-white"
            >
              Exercise description
            </label>
            <TextInput
              name="name"
              type="text"
              isRequired
              placeholder="Lifting, Running, Swimming..."
              value={formData.name}
              onChange={handleInputChange}
            />
          </div>
          <div className="mb-8">
            <label
              htmlFor="base-input"
              className="block mb-2 text-[1.2rem] font-medium text-gray-900 dark:text-white"
            >
              Calories burned
            </label>
            <TextInput
              name="calories"
              type="number"
              isRequired
              placeholder="200.24"
              value={formData.calories}
              onChange={handleInputChange}
            />
          </div>
          <div className="w-full flex lg:justify-end">
            <Button type="submit" title="Save" />
          </div>
        </form>
      </div>
    </main>
  );
}
