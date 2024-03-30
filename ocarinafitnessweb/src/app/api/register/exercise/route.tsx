import getRoutesData from "@/common/utils/requestData";
import { NextResponse } from "next/server";

export async function POST(request: Request): Promise<NextResponse> {
  if (request.method !== "POST") {
    return NextResponse.json({ status: 405, error: "Method Not Allowed" });
  }
  const body = await request.json();

  const user = await getRoutesData("user");

  try {
    const response = await fetch(`${process.env.URL}/exercise/${user.id}`, {
      body: JSON.stringify(body),
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
    });

    const createResponse = await response.json();

    return NextResponse.json(createResponse);
  } catch (error) {
    console.log(error);
    return NextResponse.next();
  }
}
