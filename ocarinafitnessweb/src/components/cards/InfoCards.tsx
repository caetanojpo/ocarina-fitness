"use client";
import { Icon } from "@iconify/react/dist/iconify.js";
import React from "react";

type InfoCardsProps = {
  bg: string;
  icon: string;
  title: string;
  value: number;
};

export default function InfoCards({ bg, icon, value, title }: InfoCardsProps) {
  return (
    <>
      <div
        className={`h-full w-full min-h-[220px] min-w-[240px] rounded-[10px] shadow-md flex flex-col justify-center items-center gap-6`}
        style={{ backgroundColor: bg }}
      >
        <Icon icon={icon} className="text-[6rem]" />
        <h2 className="text-[4rem] font-black">{value}</h2>
        <h4 className="text-[1.4rem]">{title}</h4>
      </div>
    </>
  );
}
