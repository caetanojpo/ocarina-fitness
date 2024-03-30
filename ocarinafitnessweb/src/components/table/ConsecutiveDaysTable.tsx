"use client";
import { TableType } from "@/common/types/TableType";
import React from "react";

export default function ConsecutiveDaysTable({ th, data, user }: TableType) {
  function sortByConsecutiveDays(toSort: any) {
    return toSort.sort((a: any, b: any) => {
      const daysDiff = b.consecutive - a.consecutive;

      return daysDiff !== 0 ? daysDiff : a.id - b.id;
    });
  }

  const sortedList = sortByConsecutiveDays(data);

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
          {sortedList.map((info: any) => (
            <tr
              key={info.id}
              className={`${
                user === info.username
                  ? "bg-secondary font-black text-[1.6rem]"
                  : "font-medium bg-white text-[1.2rem]"
              } border-b dark:bg-gray-800 dark:border-gray-700 `}
            >
              <th
                scope="row"
                className={`px-6 py-4 text-gray-900 whitespace-nowrap dark:text-white`}
              >
                {info.username}
              </th>
              <td className="px-6 py-4 border-l-[1px] border-solid border-lines">
                {info.consecutive}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
