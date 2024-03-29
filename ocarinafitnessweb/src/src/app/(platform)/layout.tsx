"use client"

import Image from "next/image";
import Link from "next/link";
import { Icon } from "@chakra-ui/react";
import { useEffect, useState } from "react";
import { usePathname } from "next/navigation";
import { useRouter } from "next/router";


export default function Layout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {  
    
  const [enteredAside, setEnteredAside] = useState<boolean>(false);
  const [menuClicked, setMenuClicked] = useState<boolean>(false);
  const [openedSubmenu, setOpenedSubMenu] = useState<boolean>(false);
  const [userMenu, setUserMenu] = useState<boolean>(false);

  function mouseOutOfMenu() {
    setEnteredAside(false);
    setMenuClicked(false);
    setOpenedSubMenu(false);
  }
  function mouseOnAside() {
    const windowWidth = window.innerWidth;

    if (windowWidth >= 1024) {
      setEnteredAside(true);
    }
    if (!menuClicked || !enteredAside) {
      setOpenedSubMenu(false);
    }
  }
  function mouseClicked() {
    setMenuClicked(!menuClicked);
    if (!menuClicked || !enteredAside) {
      setOpenedSubMenu(false);
    }
  }

  const menuRendering = (menuClicked: string) => {
    if (menuClicked === "user") {
      setUserMenu((prev) => !prev);
    } else if (menuClicked === "notification") {
      setUserMenu(false);
    } else if (menuClicked === "out") {
      setUserMenu(false);
    }
  };

  const icons = [
    {
      icon: "carbon:dashboard",
      alt: "Icone de Dashboard. Redireciona para até a página de dashboard",
      title: "Dashboard",
      link: "/dashboard",
      target: "_self",
    },
    {
      icon: "uiw:map",
      alt: "Icone de mapa. Redireciona para a página de Mapa da Frota",
      title: "Mapa",
      link: "/map",
      target: "_self",
    },
    {
      icon: "tabler:radar",
      alt: "Icone de rastreador. Redireciona para a pagina de rastreadores",
      title: "Rastreadores",
      link: "/trackers",
      target: "_self",
    },
    {
      icon: "material-symbols:support-agent",
      alt: "Icone de Formulario. Redireciona para pagina de Formulario",
      title: "Suporte",
      link: "https://forms.gle/aNe5NgyNAu7CPXXQ6",
      target: "_blank",
    },
  ];

 

  return  (
    <>
      <header className="bg-suport-0 relative flex h-[12vh] text-sm text-white shadow lg:text-xl">
        <div className="absolute z-10 h-full w-full bg-sidebar-bg bg-cover " />
        <nav className="z-20 flex w-full items-center justify-between relative">
          <div className={`flex h-14 flex-1`}>
            <div
              className={`transition-width  transition[justify-content] flex ease-in-out  ${
                enteredAside
                  ? "w-[300px] justify-center "
                  : "w-14 items-center justify-start"
              }`}
            >
              <Icon
                className="ml-4 flex text-[2.6rem] cursor-pointer hover:text-primary-0 lg:hidden"
               
                color="white"
                onClick={() => mouseClicked()}
              />
              <div
                className={`hidden relative ${
                  enteredAside ? "w-[300px]" : "w-16"
                } h-full lg:flex lg:ml-1 `}
              >
                <Link href="/dashboard">
                  <Image
                    className="object-contain"
                    fill
                    src={''}
                    alt="Logo Ondefy minimalista, em cores negativas (Branco)"
                  />
                </Link>
              </div>
            </div>
          </div>
          <div className=" flex flex-1 h-full  items-center justify-center ">
            <p className="hidden lg:flex lg:text-[1.6rem]">
              Segurança onde for!
            </p>
            <div className="flex lg:hidden cursor-pointer relative w-full h-full max-h-[8vh]">
              <Link href={"/"}>
                <Image
                  className="object-contain"
                  src={''}
                  fill
                  alt="Logo Ondefy"
                />
              </Link>
            </div>
          </div>
          <div className=" mr-2 flex flex-1 items-center justify-end gap-2 lg:gap-3">

          </div>
        </nav>
        {userMenu && (
          <div
            className={`z-10 flex flex-col justify-between absolute h-[150px] w-[250px] lg:w-[250px] lg:h-[150px] bg-suport-0 right-1 top-[12.5vh] shadow-xl rounded-[8px] text-white text-[1.2rem] p-6 `}
          >
            <div className={``}>
              <div className={`flex w-full items-center justify-between`}>
                <div>
                  <Icon
                    className="cursor-pointer"
                   
                    color="#1fade1"
                    width="40"
                  />
                </div>
                <div className={`flex flex-col gap-2`}>
                  <h2 className={`text-[1.6rem]`}>
                  user empresa
                  </h2>
                  <p>email</p>
                </div>
              </div>
              <div className='flex flex-col w-full my-10'>
                <ul className='flex flex-col w-full'>
                  <li className='flex w-full justify-between'>
                    <Link href={'/user'} className='w-full'>
                      <div className='flex w-full justify-between  items-center cursor-pointer hover:text-primary-0'>
                        <span>Gerenciamento de Conta</span>
                        <Icon  />
                      </div>
                    </Link>
                  </li>
                </ul>
              </div>
            </div>
            <div
              className={`flex flex-col cursor-pointer hover:text-primary-0`}
              // onClick={() => signout()}
            >
              <div className={`h-[1px] bg-[#8D8D8D] w-full mb-2 `} />
              <div className="flex justify-between items-center">
                <span>Sair da Plataforma</span>
                <Icon
                  className={`text-[1.6rem]  hover:text-primary-0`}
                 
                  color="white"
                />
              </div>
            </div>
          </div>
        )}
      </header>
      <section className="relative flex ">
        <aside
          className={`bg-suport-0 delay-50  absolute  flex-col text-sm text-white transition-all duration-200 ease-in-out lg:flex lg:w-16 lg:text-xl lg:hover:w-[300px] ${
            menuClicked ? " flex fixed h-full w-[300px]" : "hidden"
          } ${enteredAside ? "h-full lg:absolute" : "lg:relative"}  `}
          onMouseEnter={() => mouseOnAside()}
          onMouseLeave={() => mouseOutOfMenu()}
        >
          <div className="relative flex h-full flex-col">
            <div className="absolute z-10 h-full w-full bg-sidebar-bg bg-cover " />
            <div className="z-20 my-10 flex flex-col items-center justify-around ">
              {icons.map((icon, id) => (
                <Link
                  className="w-full"
                  key={id}
                  href={icon.link}
                  target={icon.target}
                >
                  <div
                    className={`delay-50 flex  cursor-pointer items-center h-24 lg:h-20 ${
                      enteredAside || menuClicked
                        ? "justify-start"
                        : "justify-center"
                    }  gap-4 transition duration-200 ease-in-out hover:bg-primary-0 `}
                  >
                    <Icon
                     
                      color="white"
                      className={`text-[3rem] lg:text-[2.5rem] ${
                        enteredAside || menuClicked ? "mx-2" : "mx-0"
                      }`}
                    />

                    {(enteredAside || menuClicked) && (
                      <p className="text-[2rem]"> {icon.title}</p>
                    )}
                  </div>
                </Link>
              ))}
              <div
                className={` w-full delay-50 flex  cursor-pointer items-center h-24 lg:h-20 ${
                  enteredAside || menuClicked
                    ? "justify-start"
                    : "justify-center"
                }  gap-4 transition duration-200 ease-in-out hover:bg-primary-0 `}
                onClick={() => setOpenedSubMenu((prev) => !prev)}
              >
                <Icon
                 
                  color="white"
                  className={`text-[3rem] lg:text-[2.5rem] ${
                    enteredAside || menuClicked ? "mx-2" : "mx-0"
                  }`}
                />
                {(enteredAside || menuClicked) && (
                  <p className="text-[2rem]">{"Cadastros"}</p>
                )}
              </div>

            </div>
            {(enteredAside || menuClicked) && (
              <div className="relative w-full h-full max-h-[120px] z-20 flex flex-1 items-center  justify-center">
                <Image
                  className="object-contain"
                  fill
                  src={''}
                  alt="Logo Ondefy"
                />
              </div>
            )}
          </div>
        </aside>
        {(enteredAside || menuClicked) && <div className="w-14"></div>}
        <main
          className={`relative z-0 w-full h-full bg-bg lg:h-[88vh] min-h-[88vh] flex ${
            enteredAside || menuClicked ? "blur-md  " : ""
          }`}
          onClick={() => menuRendering("out")}
        >
          {children}
        </main>
      </section>
    </>
  );
}
