import { cookies } from "next/headers";
import { NextResponse } from "next/server";

export async function POST(request: Request): Promise<NextResponse> {
  if (request.method !== "POST") {
    return NextResponse.json({ status: 405, error: "Method Not Allowed" });
  }
  const { username, password } = await request.json();

  const body = {
    username: username,
    password: password,
  };

  try {
    const loginRequest = await fetch(`${process.env.URL}/login`, {
      body: JSON.stringify(body),
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      cache: "no-store",
    });
    const createResponse = await loginRequest.json();

    const cookieStore = cookies();
    const maxAge = 3 * 24 * 60 * 60;

    const loginData = createResponse;
    await cookieStore.set("Authorization", loginData.token, {
      secure: true,
      maxAge: maxAge,
    });
    const token = cookieStore.get("Authorization");

    await cookieStore.set("user", JSON.stringify(loginData.user), {
      secure: true,
      maxAge: maxAge,
    });

    return await NextResponse.json(loginData, {
      headers: {
        "Access-Control-Allow-Origin": "*",
        "Access-Control-Allow-Methods": "GET, POST, PUT, DELETE, OPTIONS",
        "Access-Control-Allow-Headers": "Content-Type, Authorization",
      },
    });
  } catch (error) {
    console.log(error);
    return NextResponse.next();
  }
}
