"use client";

import Navbar from "@/components/layout/Navbar";
import SideBar from "@/components/layout/SideBar";


export default function Layout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <>
      <section className="relative flex w-full h-full bg-light">
        <SideBar />
        <div className="flex flex-col w-full h-full">
         <Navbar />
          <main
            className={`relative z-0 w-full h-full bg-light lg:h-[90vh] min-h-[90vh] flex px-20 py-4 `}
          >
            {children}
          </main>
        </div>
      </section>
    </>
  );
}
