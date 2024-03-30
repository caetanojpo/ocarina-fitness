"use client"
import { Icon } from '@iconify/react/dist/iconify.js';
import Link from 'next/link';
import React,{useState, useEffect} from 'react'

type MenuProps = {
    stateProps:boolean;
}

export default function Menu({stateProps}: MenuProps) {
    
    const [state, setState] = useState(false);


    useEffect(() => {
      setState(stateProps)
        console.log(stateProps)
    }, [stateProps])
    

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
    <div className={` ${state ? 'flex' : 'hidden'} h-full w-3/4 absolute z-20 bg-primary right-0`}>
         <div className="flex w-full h-[80%] justify-center p-6 fixed text-light">
            <ul className="flex flex-col w-full gap-20">
              {icons.map((icon, index) => (
                <li
                  className="text-[1.8rem] w-full hover:text-dark"
                  key={index}
                >
                  <Link
                    href={icon.link}
                    className="flex w-full items-center gap-6 "
                  >
                    <Icon icon={icon.icon} className="text-[30px]" />
                    {icon.title}
                  </Link>
                </li>
              ))}
            </ul>
          </div>
    </div>
  )
}
