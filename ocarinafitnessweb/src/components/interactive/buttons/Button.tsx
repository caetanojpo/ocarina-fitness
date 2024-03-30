import React from "react";

type ButtonProps = {
  type?: "button" | "submit" | "reset";
  secondary?: boolean;
  text?: string;
  title: string;
};
export default function Button({
  type = "button",
  secondary = false,
  text = "text-[2rem]",
  title,
}: ButtonProps) {
  return (
    <button
      type={type}
      className={`text-white ${
        secondary
          ? "bg-transparent hover:bg-primary border-4 border-solid border-primary"
          : "bg-primary hover:bg-dark"
      } transition-all duration-300 ease-in-out focus:ring-3 focus:ring-secondary font-bold rounded-lg ${text} px-10 py-5 me-2 mb-2 w-full lg:w-1/4 `}
    >
      {title}
    </button>
  );
}
