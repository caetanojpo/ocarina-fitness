"use client";

import Image from "next/image";
import logo from "@/assets/logo.png";
import LoginInput from "@/components/interactive/forms/LoginInput";
import Button from "@/components/interactive/buttons/Button";
import Link from "next/link";
import { Icon } from "@iconify/react/dist/iconify.js";
import { useRouter } from "next/navigation";
import { useState } from "react";

export default function Home() {
  const router = useRouter();
  const [loginIn, setLoginIn] = useState(false);
  const [reqState, setReqState] = useState(true);

  const [formData, setFormData] = useState({
    username: "",
    password: "",
  });

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prevData) => ({
      ...prevData,
      [name]: value,
    }));
  };

  const submitLogin = async (event: React.FormEvent) => {
    try {
      event.preventDefault();
      setLoginIn(true);
      const authResponse = await fetch(`/api/login`, {
        method: "POST",
        body: JSON.stringify(formData),
      });

      const authorized = await authResponse.json();

      // setUserInfo(authorized);
      router.push("/dashboard");
    } catch (error) {
      console.log(error);
      setReqState(false);
      setTimeout(() => {
        setReqState(true);
        setLoginIn(false);
      }, 3000);
    }

    setFormData({
      username: "",
      password: "",
    });
  };

  return (
    <>
      <main className="h-screen w-screen flex">
        <section className="h-full w-full lg:w-[35%] order-2 flex flex-col px-20">
          <div
            className={`relative w-full h-[60%] flex items-center justify-center`}
          >
            <Image
              alt="Logo Ocarina Fitness"
              src={logo}
              fill
              className="object-contain "
            />
          </div>
          <div className="w-full h-full flex flex-col">
            <h3 className="text-[1.8rem] my-14 font-light">
              Enter your credentials
            </h3>
            <form method="#" onSubmit={submitLogin}>
              <div className="w-full gap-2 flex flex-col lg:gap-3 mb-10 lg:mb-16">
                <LoginInput
                  name="username"
                  label="Username"
                  propsType="username"
                  isRequired
                  placeholder="username"
                  textColor="black"
                  icon="mdi:user"
                  value={formData.username}
                  onChange={handleInputChange}
                />
                <div className="mt-4" />
                <LoginInput
                  name="password"
                  label="Password"
                  propsType="password"
                  isRequired
                  placeholder="********"
                  textColor="black"
                  icon="mdi:password-outline"
                  value={formData.password}
                  onChange={handleInputChange}
                />
              </div>
              <div className="w-full flex items-center justify-center ">
                <Button type="submit" title="Login" />
              </div>
            </form>
          </div>
        </section>
        <section className="h-full w-[65%] order-1 hidden lg:flex bg-login bg-cover relative text-light">
          <div className="absolute h-full w-full bg-primary z-10 opacity-[0.7]" />
          <div className="h-full w-full flex flex-col z-20 items-center p-16">
            <div className="h-2/4 w-1/2 flex flex-col items-center">
              <h1 className="text-[5rem] mt-20 mb-40">OCARINA FITNESS</h1>
              <p className="text-[1.4rem] font-thin text-center">
                Ocarina Fitness is a comprehensive web-based solution designed
                to help you achieve your health and fitness goals. Through a
                user-friendly website and mobile app, Ocarina Fitness provides
                you with everything you need to get started on your journey to a
                healthier lifestyle.
              </p>
            </div>
            <div className="h-2/4 w-full flex flex-col items-center justify-between">
              <div className="w-1/2 flex flex-col gap-20 text-[1.2rem] ">
                <div>
                  <Link href="/">
                    <div className="w-full h-full flex items-center gap-6">
                      <Icon icon="mdi:instagram" className="text-[2rem]" />
                      <span className="font-thin">@ocarinafitness</span>
                    </div>
                  </Link>
                </div>
                <div>
                  <Link href="/">
                    <div className="w-full h-full flex items-center gap-6">
                      <Icon icon="mdi:linkedin" className="text-[2rem]" />
                      <span className="font-thin">/ocarinafitness</span>
                    </div>
                  </Link>
                </div>
              </div>
              <div className="flex w-full justify-center items-center gap-20 text-[1.6rem]">
                <Link href="/">contact</Link>
                <div className="w-[1px] h-8 bg-light" />
                <Link href="/">about</Link>
              </div>
            </div>
          </div>
        </section>
      </main>
    </>
  );
}
