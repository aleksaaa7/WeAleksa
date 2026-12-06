export interface LoginRequest {
  userName: string
  password: string
}
export interface RegisterRequest{
    userName: string
    password: string
    displayName: string
    inviteCode: string
}
export interface AuthResponse{
    accessToken: string
    refreshToken: string
    userName: string
    displayName: string
}
export interface RefreshRequest{
    refreshToken: string
}