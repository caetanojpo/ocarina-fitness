import Image from 'next/image'
import Link from 'next/link'
import { Icon } from "@iconify/react";
import React from 'react';
import logo from "@/assets/logo.png";

export default function SideBar() {

    
  const icons = [
    {
      icon: "carbon:dashboard",
      alt: "Dashboard icon",
      title: "Dashboard",
      link: "/dashboard",
      target: "_self",
    },
    {
      icon: "material-symbols:exercise-outline",
      alt: "Register exercise icon",
      title: "Exercises",
      link: "/register",
      target: "_self",
    },
    {
      icon: "ri:admin-fill",
      alt: "Admin icon",
      title: "Admin",
      link: "/admin",
      target: "_self",
    },
  ];

  return (
    <>
    <aside className="h-screen w-[200px] border-r-[1px] border-solid border-lines hidden lg:flex flex-col  items-center ">
          <div
            className={`relative w-full h-[20%] flex items-center justify-center`}
          >
            <Link href="/dashboard" className="h-full w-full flex">
              <Image
                alt="Logo Ocarina Fitness"
                src={logo}
                fill
                className="object-contain "
              />
            </Link>
          </div>
          <div className="flex w-full h-[80%] justify-center p-6">
            <ul className="flex flex-col w-full gap-10">
              {icons.map((icon, index) => (
                <li
                  className="text-[1.6rem] w-full hover:text-primary"
                  key={index}
                >
                  <Link
                    href={icon.link}
                    className="flex w-full items-center gap-6 "
                  >
                    <Icon icon={icon.icon} className="text-[25px]" />
                    {icon.title}
                  </Link>
                </li>
              ))}
            </ul>
          </div>
        </aside>
    </>
  )
}
