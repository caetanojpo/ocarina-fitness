"use client";

import { Icon } from "@iconify/react/dist/iconify.js";
import React, { useEffect, useState } from "react";

type LoginInputProps = {
  label?: string;
  name: string;
  propsType?: string;
  isRequired?: boolean;
  placeholder?: string;
  value?: string;
  textColor?: string;
  state?: boolean;
  error?: boolean;
  icon:string,
  onChange?: (e: React.ChangeEvent<HTMLInputElement>) => void;
};

export default function LoginInput({
  name,
  label = "",
  propsType = "text",
  isRequired = false,
  placeholder = "",
  textColor = "",
  value,
  icon,
  onChange,
}: LoginInputProps) {
  const [showPass, setShowPass] = useState(false);
  const [type, setType] = useState<string>(propsType);

  const originalType = propsType;

  const changeViewPass = () => {
    !showPass ? setType("text") : setType("password");
    setShowPass((prev) => !prev);
  };
  return (
    <label
      className={`flex flex-col text-${
        !textColor ? "[#F5FCFF]" : textColor
      } w-full gap-1 lg:text-[1.4rem]`}
    >
      {label}
      <div
        className={`flex w-full bg-transparent py-1 items-center rounded-[2px] lg:py-2 text-black border-b-2 border-solid border-primary`}
      >
        <Icon
            className="text-primary-0 text-[1.6rem] lg:text-[2.4rem] cursor-pointer mr-4"
            icon={icon}
            color={"#79031D"}
            onClick={changeViewPass}
          />
        <input
          name={name}
          type={type}
          required={isRequired}
          placeholder={placeholder}
          value={value}
          className={`w-full py-3 bg-transparent focus:outline-0`}
          onChange={onChange}
        />
        {originalType === "password" ? (
          <Icon
            className="text-primary-0 text-[1.6rem] mr-2 lg:text-[2.4rem] cursor-pointer "
            icon={!showPass ? "mdi:show" : "mdi:hide"}
            color={"#79031D"}
            onClick={changeViewPass}
          />
        ) : (
          ""
        )}
      </div>
    </label>
  );
}
