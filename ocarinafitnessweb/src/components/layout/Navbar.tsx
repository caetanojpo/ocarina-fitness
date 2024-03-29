import React from 'react';
import { Icon } from "@iconify/react";

export default function Navbar() {
  return (
    <>
     <header className="h-[10vh] w-full flex items-center px-10 justify-between">
            <div className="flex text-[1.8rem] font-bold gap-4 items-center">
              <h3>Hello {}. Nice to see you here!</h3>
              <Icon icon="ri:user-smile-line" className="text-[2.4rem]" />
            </div>
            <div className="flex w-[20%] h-full justify-end items-center">
              <div className="bg-primary w-[50px] h-[50px] rounded-full relative flex justify-center items-center">
                <Icon icon="mdi:user" className="text-[4rem]" color="white" />
              </div>
            </div>
          </header>

    </>
  )
}
