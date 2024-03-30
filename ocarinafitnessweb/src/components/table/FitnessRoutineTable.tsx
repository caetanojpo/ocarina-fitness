"use client";
import { TableType } from "@/common/types/TableType";
import React from "react";

export default function FitnessRoutineTable({ th, data }: TableType) {
  return (
    <div className="relative overflow-x-auto">
      <table className="w-full text-sm text-left rtl:text-right text-gray-500 dark:text-gray-400">
        <thead className="text-xs text-gray-700 uppercase bg-gray-50 dark:bg-gray-700 dark:text-gray-400">
          <tr>
            {th.map((head, index) => (
              <th key={index} scope="col" className="px-6 py-3 text-[1.2rem]">
                {head}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {data.map((info, index) => (
            <tr
              key={index}
              className="bg-white border-b dark:bg-gray-800 dark:border-gray-700 text-[1.2rem]"
            >
              <th
                scope="row"
                className="px-6 py-4 font-medium text-gray-900 whitespace-nowrap dark:text-white"
              >
                {info.name}
              </th>
              <td className="px-6 py-4 border-l-[1px] border-solid border-lines">
                {info.calories}
              </td>
              <td className="px-6 py-4 border-l-[1px] border-solid border-lines">
                {info.createdAt}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
