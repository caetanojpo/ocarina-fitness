"use server";
import { cookies } from "next/headers";

export default async function getRoutesData(
  dataName: string,
  specifiedReturnValue?: string
) {
  let selectedCookieName = null;
  switch (dataName) {
    case "user":
      selectedCookieName = "user";
      break;
    case "token":
      selectedCookieName = "Authorization";
      break;
    default:
      return;
  }

  const cookieStore = cookies();
  const rescuedCookie = cookieStore.get(selectedCookieName)?.value;

  if (!rescuedCookie || rescuedCookie == null) {
    return undefined;
  }

  let returnCookie =
    selectedCookieName === "user"
      ? await JSON.parse(rescuedCookie)
      : rescuedCookie;

  if (selectedCookieName === "user" && specifiedReturnValue) {
    returnCookie = returnCookie[specifiedReturnValue];
  }

  return returnCookie;
}
