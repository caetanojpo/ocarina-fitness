"use client";
import React from "react";

type LoginInputProps = {
  name: string;
  type?: string;
  isRequired?: boolean;
  placeholder?: string;
  value?: any;
  onChange?: (e: React.ChangeEvent<HTMLInputElement>) => void;
};

export default function TextInput({
  name,
  type = "text",
  isRequired = false,
  placeholder = "",
  value,
  onChange,
}: LoginInputProps) {
  return (
    <input
      id="base-input"
      className="bg-gray-50 border border-gray-300 text-gray-900 text-[1.4rem] rounded-lg focus:ring-blue-500 focus:border-blue-500 block w-full p-4  shadow-inner"
      name={name}
      type={type}
      required={isRequired}
      placeholder={placeholder}
      value={value}
      onChange={onChange}
    />
  );
}
