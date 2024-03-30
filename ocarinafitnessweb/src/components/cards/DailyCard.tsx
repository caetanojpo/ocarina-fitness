"use client"
import { Icon } from "@iconify/react/dist/iconify.js";
import React from "react";

export default function DailyCard() {
    const thumbs = {
        positive: 'material-symbols:thumb-up',
        negative: 'material-symbols:thumb-down'
    }
  return (
    <div className="h-full w-full bg-primary max-h-[90px] rounded-[10px] shadow-lg flex items-center text-light px-6 gap-10">
      <Icon icon={thumbs.negative} className='text-[5rem]'/>
      <h3 className='text-[2rem]'>Minimum achieved today</h3>
    </div>
  );
}
