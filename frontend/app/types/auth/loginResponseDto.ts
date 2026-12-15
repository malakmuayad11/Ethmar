export interface LoginResponseDto {
  readonly userId: number;
  accessToken: string;
  refreshToken: string;
}
