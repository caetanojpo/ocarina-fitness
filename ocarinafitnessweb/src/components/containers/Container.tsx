import React from "react";

type ContainerProps = {
  children: React.ReactNode;
};

export default function Container({ children }: ContainerProps) {
  return (
    <div className="h-full w-full flex bg-white rounded-[10px] shadow-md p-6">
      {children}
    </div>
  );
}
